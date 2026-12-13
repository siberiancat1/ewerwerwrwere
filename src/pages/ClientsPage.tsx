import { useEffect, useState } from 'react';
import {
  Table,
  Button,
  Input,
  Select,
  Space,
  Modal,
  Form,
  message,
  Typography,
  Popconfirm,
} from 'antd';
import { PlusOutlined, SearchOutlined, EditOutlined, DeleteOutlined, EyeOutlined } from '@ant-design/icons';
import { useNavigate } from 'react-router-dom';
import { clientService } from '../services/clientService';
import type { Client, CreateClientDto, UpdateClientDto, ClientStatus } from '../types';
import { getClientStatusTag, formatDate } from '../utils/formatters';

const { Title } = Typography;

const ClientsPage: React.FC = () => {
  const navigate = useNavigate();
  const [clients, setClients] = useState<Client[]>([]);
  const [loading, setLoading] = useState(false);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [search, setSearch] = useState('');
  const [statusFilter, setStatusFilter] = useState<ClientStatus | null>(null);
  const [modalVisible, setModalVisible] = useState(false);
  const [editingClient, setEditingClient] = useState<Client | null>(null);
  const [form] = Form.useForm();

  useEffect(() => {
    loadClients();
  }, [page, statusFilter]);

  const loadClients = async () => {
    setLoading(true);
    try {
      const response = await clientService.getClients({
        search: search || undefined,
        status: statusFilter || undefined,
        page,
        pageSize: 10,
      });
      setClients(response.items);
      setTotalCount(response.totalCount);
    } catch {
      message.error('Ошибка загрузки клиентов');
    } finally {
      setLoading(false);
    }
  };

  const handleSearch = () => {
    setPage(1);
    loadClients();
  };

  const handleCreate = () => {
    setEditingClient(null);
    form.resetFields();
    setModalVisible(true);
  };

  const handleEdit = (client: Client) => {
    setEditingClient(client);
    form.setFieldsValue({
      fullName: client.fullName,
      phone: client.phone,
      email: client.email,
      status: client.status,
    });
    setModalVisible(true);
  };

  const handleDelete = async (id: string) => {
    try {
      await clientService.deleteClient(id);
      message.success('Клиент удалён');
      loadClients();
    } catch {
      message.error('Ошибка удаления клиента');
    }
  };

  const handleSubmit = async () => {
    try {
      const values = await form.validateFields();
      if (editingClient) {
        const dto: UpdateClientDto = values;
        await clientService.updateClient(editingClient.id, dto);
        message.success('Клиент обновлён');
      } else {
        const dto: CreateClientDto = values;
        await clientService.createClient(dto);
        message.success('Клиент создан');
      }
      setModalVisible(false);
      loadClients();
    } catch {
      // validation error
    }
  };

  const columns = [
    {
      title: 'ФИО',
      dataIndex: 'fullName',
      key: 'fullName',
      render: (text: string, record: Client) => (
        <a onClick={() => navigate(`/clients/${record.id}`)}>{text}</a>
      ),
    },
    {
      title: 'Телефон',
      dataIndex: 'phone',
      key: 'phone',
    },
    {
      title: 'Email',
      dataIndex: 'email',
      key: 'email',
    },
    {
      title: 'Дата регистрации',
      dataIndex: 'registrationDate',
      key: 'registrationDate',
      render: (date: string) => formatDate(date),
    },
    {
      title: 'Статус',
      dataIndex: 'status',
      key: 'status',
      render: (status: ClientStatus) => getClientStatusTag(status),
    },
    {
      title: 'Действия',
      key: 'actions',
      render: (_: unknown, record: Client) => (
        <Space>
          <Button
            type="link"
            icon={<EyeOutlined />}
            onClick={() => navigate(`/clients/${record.id}`)}
          />
          <Button
            type="link"
            icon={<EditOutlined />}
            onClick={() => handleEdit(record)}
          />
          <Popconfirm
            title="Удалить клиента?"
            onConfirm={() => handleDelete(record.id)}
            okText="Да"
            cancelText="Нет"
          >
            <Button type="link" danger icon={<DeleteOutlined />} />
          </Popconfirm>
        </Space>
      ),
    },
  ];

  return (
    <div>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 16 }}>
        <Title level={3} style={{ margin: 0 }}>Клиенты</Title>
        <Button type="primary" icon={<PlusOutlined />} onClick={handleCreate}>
          Новый клиент
        </Button>
      </div>

      <Space style={{ marginBottom: 16 }} wrap>
        <Input
          placeholder="Поиск по ФИО или телефону"
          prefix={<SearchOutlined />}
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          onPressEnter={handleSearch}
          style={{ width: 300 }}
          allowClear
        />
        <Select
          placeholder="Статус"
          value={statusFilter}
          onChange={(val) => { setStatusFilter(val); setPage(1); }}
          allowClear
          style={{ width: 150 }}
          options={[
            { value: 'Active', label: 'Активен' },
            { value: 'Inactive', label: 'Неактивен' },
            { value: 'Blocked', label: 'Заблокирован' },
          ]}
        />
        <Button onClick={handleSearch}>Найти</Button>
      </Space>

      <Table
        columns={columns}
        dataSource={clients}
        rowKey="id"
        loading={loading}
        pagination={{
          current: page,
          total: totalCount,
          pageSize: 10,
          onChange: setPage,
          showTotal: (total) => `Всего: ${total}`,
        }}
      />

      <Modal
        title={editingClient ? 'Редактировать клиента' : 'Новый клиент'}
        open={modalVisible}
        onOk={handleSubmit}
        onCancel={() => setModalVisible(false)}
        okText="Сохранить"
        cancelText="Отмена"
      >
        <Form form={form} layout="vertical">
          <Form.Item
            name="fullName"
            label="ФИО"
            rules={[{ required: true, message: 'Введите ФИО' }]}
          >
            <Input placeholder="Иванов Иван Иванович" />
          </Form.Item>
          <Form.Item
            name="phone"
            label="Телефон"
            rules={[{ required: true, message: 'Введите телефон' }]}
          >
            <Input placeholder="+7 (999) 123-45-67" />
          </Form.Item>
          <Form.Item
            name="email"
            label="Email"
            rules={[
              { required: true, message: 'Введите email' },
              { type: 'email', message: 'Некорректный email' },
            ]}
          >
            <Input placeholder="example@mail.com" />
          </Form.Item>
          <Form.Item
            name="status"
            label="Статус"
            rules={[{ required: true, message: 'Выберите статус' }]}
            initialValue="Active"
          >
            <Select
              options={[
                { value: 'Active', label: 'Активен' },
                { value: 'Inactive', label: 'Неактивен' },
                { value: 'Blocked', label: 'Заблокирован' },
              ]}
            />
          </Form.Item>
        </Form>
      </Modal>
    </div>
  );
};

export default ClientsPage;
