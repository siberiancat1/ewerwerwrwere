import { useEffect, useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import {
  Card,
  Descriptions,
  Table,
  Button,
  Typography,
  Space,
  Tabs,
  Spin,
  message,
  Modal,
  Form,
  Select,
  DatePicker,
  InputNumber,
} from 'antd';
import { ArrowLeftOutlined, PlusOutlined } from '@ant-design/icons';
import { clientService } from '../services/clientService';
import { membershipService } from '../services/membershipService';
import { visitService } from '../services/visitService';
import type { Client, Membership, Visit, CreateMembershipDto, CreateVisitDto, MembershipType } from '../types';
import { getClientStatusTag, getMembershipStatusTag, getMembershipTypeLabel, formatDate, formatDateTime } from '../utils/formatters';

const { Title } = Typography;

const ClientDetailPage: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const [client, setClient] = useState<Client | null>(null);
  const [memberships, setMemberships] = useState<Membership[]>([]);
  const [visits, setVisits] = useState<Visit[]>([]);
  const [loading, setLoading] = useState(true);
  const [membershipModalVisible, setMembershipModalVisible] = useState(false);
  const [visitModalVisible, setVisitModalVisible] = useState(false);
  const [membershipForm] = Form.useForm();
  const [visitForm] = Form.useForm();

  useEffect(() => {
    if (id) {
      loadClientData();
    }
  }, [id]);

  const loadClientData = async () => {
    setLoading(true);
    try {
      const [clientData, membershipsData, visitsData] = await Promise.all([
        clientService.getClientById(id!),
        membershipService.getMemberships({ clientId: id! }),
        visitService.getVisits({ clientId: id! }),
      ]);
      setClient(clientData);
      setMemberships(membershipsData.items);
      setVisits(visitsData.items);
    } catch {
      message.error('Ошибка загрузки данных клиента');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateMembership = async () => {
    try {
      const values = await membershipForm.validateFields();
      const dto: CreateMembershipDto = {
        type: values.type,
        startDate: values.startDate.format('YYYY-MM-DD'),
        totalVisits: values.totalVisits,
        clientId: id!,
      };
      await membershipService.createMembership(dto);
      message.success('Абонемент создан');
      setMembershipModalVisible(false);
      membershipForm.resetFields();
      loadClientData();
    } catch {
      // validation error
    }
  };

  const handleCreateVisit = async () => {
    try {
      const values = await visitForm.validateFields();
      const dto: CreateVisitDto = {
        membershipId: values.membershipId,
        trainer: values.trainer || null,
        userId: 'system',
      };
      await visitService.createVisit(dto);
      message.success('Посещение зарегистрировано');
      setVisitModalVisible(false);
      visitForm.resetFields();
      loadClientData();
    } catch {
      // validation error
    }
  };

  if (loading) {
    return <Spin size="large" style={{ display: 'block', margin: '100px auto' }} />;
  }

  if (!client) {
    return <div>Клиент не найден</div>;
  }

  const activeMemberships = memberships.filter((m) => m.status === 'Active');

  const membershipColumns = [
    {
      title: 'Тип',
      dataIndex: 'type',
      key: 'type',
      render: (type: MembershipType) => getMembershipTypeLabel(type),
    },
    {
      title: 'Начало',
      dataIndex: 'startDate',
      key: 'startDate',
      render: (date: string) => formatDate(date),
    },
    {
      title: 'Окончание',
      dataIndex: 'endDate',
      key: 'endDate',
      render: (date: string) => formatDate(date),
    },
    {
      title: 'Посещения',
      key: 'visits',
      render: (_: unknown, record: Membership) => `${record.usedVisits} / ${record.totalVisits}`,
    },
    {
      title: 'Статус',
      dataIndex: 'status',
      key: 'status',
      render: (status: string) => getMembershipStatusTag(status as any),
    },
  ];

  const visitColumns = [
    {
      title: 'Дата и время',
      dataIndex: 'dateTime',
      key: 'dateTime',
      render: (date: string) => formatDateTime(date),
    },
    {
      title: 'Тренер',
      dataIndex: 'trainer',
      key: 'trainer',
      render: (trainer: string | null) => trainer || '—',
    },
    {
      title: 'Абонемент',
      key: 'membership',
      render: (_: unknown, record: Visit) => {
        const membership = memberships.find((m) => m.id === record.membershipId);
        return membership ? getMembershipTypeLabel(membership.type) : '—';
      },
    },
  ];

  return (
    <div>
      <Button
        icon={<ArrowLeftOutlined />}
        onClick={() => navigate('/clients')}
        style={{ marginBottom: 16 }}
      >
        Назад к списку
      </Button>

      <Card style={{ marginBottom: 16 }}>
        <Descriptions title={<Title level={4} style={{ margin: 0 }}>{client.fullName}</Title>}>
          <Descriptions.Item label="Телефон">{client.phone}</Descriptions.Item>
          <Descriptions.Item label="Email">{client.email}</Descriptions.Item>
          <Descriptions.Item label="Дата регистрации">{formatDate(client.registrationDate)}</Descriptions.Item>
          <Descriptions.Item label="Статус">{getClientStatusTag(client.status)}</Descriptions.Item>
        </Descriptions>
      </Card>

      <Tabs
        items={[
          {
            key: 'memberships',
            label: `Абонементы (${memberships.length})`,
            children: (
              <div>
                <Button
                  type="primary"
                  icon={<PlusOutlined />}
                  onClick={() => setMembershipModalVisible(true)}
                  style={{ marginBottom: 16 }}
                >
                  Новый абонемент
                </Button>
                <Table
                  columns={membershipColumns}
                  dataSource={memberships}
                  rowKey="id"
                  pagination={false}
                />
              </div>
            ),
          },
          {
            key: 'visits',
            label: `Посещения (${visits.length})`,
            children: (
              <div>
                <Button
                  type="primary"
                  icon={<PlusOutlined />}
                  onClick={() => {
                    visitForm.resetFields();
                    setVisitModalVisible(true);
                  }}
                  style={{ marginBottom: 16 }}
                  disabled={activeMemberships.length === 0}
                >
                  Зарегистрировать посещение
                </Button>
                {activeMemberships.length === 0 && (
                  <div style={{ color: '#ff4d4f', marginBottom: 16 }}>
                    Нет активных абонементов для регистрации посещения
                  </div>
                )}
                <Table
                  columns={visitColumns}
                  dataSource={visits}
                  rowKey="id"
                  pagination={{ pageSize: 10 }}
                />
              </div>
            ),
          },
        ]}
      />

      {/* Create Membership Modal */}
      <Modal
        title="Новый абонемент"
        open={membershipModalVisible}
        onOk={handleCreateMembership}
        onCancel={() => setMembershipModalVisible(false)}
        okText="Создать"
        cancelText="Отмена"
      >
        <Form form={membershipForm} layout="vertical">
          <Form.Item
            name="type"
            label="Тип абонемента"
            rules={[{ required: true, message: 'Выберите тип' }]}
          >
            <Select
              options={[
                { value: 'Monthly', label: 'Месячный' },
                { value: 'Quarterly', label: 'Квартальный' },
                { value: 'HalfYearly', label: 'Полугодовой' },
                { value: 'Yearly', label: 'Годовой' },
                { value: 'Single', label: 'Разовый' },
              ]}
            />
          </Form.Item>
          <Form.Item
            name="startDate"
            label="Дата начала"
            rules={[{ required: true, message: 'Выберите дату' }]}
          >
            <DatePicker style={{ width: '100%' }} />
          </Form.Item>
          <Form.Item
            name="totalVisits"
            label="Количество посещений (0 = безлимит)"
            rules={[{ required: true, message: 'Укажите количество' }]}
            initialValue={0}
          >
            <InputNumber min={0} style={{ width: '100%' }} />
          </Form.Item>
        </Form>
      </Modal>

      {/* Create Visit Modal */}
      <Modal
        title="Регистрация посещения"
        open={visitModalVisible}
        onOk={handleCreateVisit}
        onCancel={() => setVisitModalVisible(false)}
        okText="Зарегистрировать"
        cancelText="Отмена"
      >
        <Form form={visitForm} layout="vertical">
          <Form.Item
            name="membershipId"
            label="Абонемент"
            rules={[{ required: true, message: 'Выберите абонемент' }]}
          >
            <Select
              options={activeMemberships.map((m) => ({
                value: m.id,
                label: `${getMembershipTypeLabel(m.type)} (${m.usedVisits}/${m.totalVisits || '∞'} посещений)`,
              }))}
            />
          </Form.Item>
          <Form.Item name="trainer" label="Тренер (необязательно)">
            <Select
              allowClear
              placeholder="Выберите тренера"
              options={[
                { value: 'Иванов А.С.', label: 'Иванов А.С.' },
                { value: 'Петрова М.В.', label: 'Петрова М.В.' },
                { value: 'Сидоров К.Л.', label: 'Сидоров К.Л.' },
              ]}
            />
          </Form.Item>
        </Form>
      </Modal>
    </div>
  );
};

export default ClientDetailPage;
