import { useEffect, useState } from 'react';
import {
  Table,
  Button,
  Select,
  Space,
  Typography,
  message,
  Modal,
  Form,
  DatePicker,
  InputNumber,
  Tag,
} from 'antd';
import { EyeOutlined, PauseCircleOutlined, PlayCircleOutlined } from '@ant-design/icons';
import { useNavigate } from 'react-router-dom';
import { membershipService } from '../services/membershipService';
import type { Membership, MembershipStatus, RenewMembershipDto } from '../types';
import { getMembershipStatusTag, getMembershipTypeLabel, formatDate } from '../utils/formatters';

const { Title } = Typography;

const MembershipsPage: React.FC = () => {
  const navigate = useNavigate();
  const [memberships, setMemberships] = useState<Membership[]>([]);
  const [loading, setLoading] = useState(false);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [statusFilter, setStatusFilter] = useState<MembershipStatus | null>(null);
  const [renewModalVisible, setRenewModalVisible] = useState(false);
  const [selectedMembership, setSelectedMembership] = useState<Membership | null>(null);
  const [renewForm] = Form.useForm();

  useEffect(() => {
    loadMemberships();
  }, [page, statusFilter]);

  const loadMemberships = async () => {
    setLoading(true);
    try {
      const response = await membershipService.getMemberships({
        status: statusFilter || undefined,
        page,
        pageSize: 10,
      });
      setMemberships(response.items);
      setTotalCount(response.totalCount);
    } catch {
      message.error('Ошибка загрузки абонементов');
    } finally {
      setLoading(false);
    }
  };

  const handleRenew = (membership: Membership) => {
    setSelectedMembership(membership);
    renewForm.resetFields();
    setRenewModalVisible(true);
  };

  const handleRenewSubmit = async () => {
    try {
      const values = await renewForm.validateFields();
      const dto: RenewMembershipDto = {
        membershipId: selectedMembership!.id,
        newEndDate: values.newEndDate.format('YYYY-MM-DD'),
        additionalVisits: values.additionalVisits || 0,
      };
      await membershipService.renewMembership(dto);
      message.success('Абонемент продлён');
      setRenewModalVisible(false);
      loadMemberships();
    } catch {
      // validation error
    }
  };

  const handleFreeze = async (id: string) => {
    try {
      await membershipService.freezeMembership(id);
      message.success('Абонемент заморожен');
      loadMemberships();
    } catch {
      message.error('Ошибка заморозки абонемента');
    }
  };

  const handleUnfreeze = async (id: string) => {
    try {
      await membershipService.unfreezeMembership(id);
      message.success('Абонемент разморожен');
      loadMemberships();
    } catch {
      message.error('Ошибка разморозки абонемента');
    }
  };

  const columns = [
    {
      title: 'Клиент',
      key: 'client',
      render: (_: unknown, record: Membership) => (
        <a onClick={() => navigate(`/clients/${record.clientId}`)}>
          {record.client?.fullName || record.clientId}
        </a>
      ),
    },
    {
      title: 'Тип',
      dataIndex: 'type',
      key: 'type',
      render: (type: string) => getMembershipTypeLabel(type),
    },
    {
      title: 'Период',
      key: 'period',
      render: (_: unknown, record: Membership) => (
        <span>{formatDate(record.startDate)} — {formatDate(record.endDate)}</span>
      ),
    },
    {
      title: 'Посещения',
      key: 'visits',
      render: (_: unknown, record: Membership) => {
        const remaining = record.totalVisits > 0 ? record.totalVisits - record.usedVisits : null;
        return (
          <Space>
            <span>{record.usedVisits} / {record.totalVisits || '∞'}</span>
            {remaining !== null && (
              <Tag color={remaining > 0 ? 'green' : 'red'}>
                осталось: {remaining}
              </Tag>
            )}
          </Space>
        );
      },
    },
    {
      title: 'Статус',
      dataIndex: 'status',
      key: 'status',
      render: (status: MembershipStatus) => getMembershipStatusTag(status),
    },
    {
      title: 'Действия',
      key: 'actions',
      render: (_: unknown, record: Membership) => (
        <Space>
          <Button
            type="link"
            icon={<EyeOutlined />}
            onClick={() => navigate(`/clients/${record.clientId}`)}
          />
          {record.status === 'Active' && (
            <Button
              type="link"
              icon={<PauseCircleOutlined />}
              onClick={() => handleFreeze(record.id)}
              title="Заморозить"
            />
          )}
          {record.status === 'Frozen' && (
            <Button
              type="link"
              icon={<PlayCircleOutlined />}
              onClick={() => handleUnfreeze(record.id)}
              title="Разморозить"
            />
          )}
          {(record.status === 'Active' || record.status === 'Expired') && (
            <Button
              type="link"
              onClick={() => handleRenew(record)}
            >
              Продлить
            </Button>
          )}
        </Space>
      ),
    },
  ];

  return (
    <div>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 16 }}>
        <Title level={3} style={{ margin: 0 }}>Абонементы</Title>
      </div>

      <Space style={{ marginBottom: 16 }}>
        <Select
          placeholder="Статус"
          value={statusFilter}
          onChange={(val) => { setStatusFilter(val); setPage(1); }}
          allowClear
          style={{ width: 200 }}
          options={[
            { value: 'Active', label: 'Активен' },
            { value: 'Expired', label: 'Просрочен' },
            { value: 'Completed', label: 'Завершён' },
            { value: 'Frozen', label: 'Заморожен' },
          ]}
        />
      </Space>

      <Table
        columns={columns}
        dataSource={memberships}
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

      {/* Renew Modal */}
      <Modal
        title="Продление абонемента"
        open={renewModalVisible}
        onOk={handleRenewSubmit}
        onCancel={() => setRenewModalVisible(false)}
        okText="Продлить"
        cancelText="Отмена"
      >
        {selectedMembership && (
          <div style={{ marginBottom: 16 }}>
            <p><strong>Клиент:</strong> {selectedMembership.client?.fullName}</p>
            <p><strong>Текущая дата окончания:</strong> {formatDate(selectedMembership.endDate)}</p>
          </div>
        )}
        <Form form={renewForm} layout="vertical">
          <Form.Item
            name="newEndDate"
            label="Новая дата окончания"
            rules={[{ required: true, message: 'Выберите дату' }]}
          >
            <DatePicker style={{ width: '100%' }} />
          </Form.Item>
          <Form.Item
            name="additionalVisits"
            label="Дополнительные посещения (0 = не менять)"
            initialValue={0}
          >
            <InputNumber min={0} style={{ width: '100%' }} />
          </Form.Item>
        </Form>
      </Modal>
    </div>
  );
};

export default MembershipsPage;
