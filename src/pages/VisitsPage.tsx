import { useEffect, useState } from 'react';
import {
  Table,
  Typography,
  Space,
  DatePicker,
  message,
} from 'antd';
import { useNavigate } from 'react-router-dom';
import { visitService } from '../services/visitService';
import type { Visit } from '../types';
import { formatDateTime, getMembershipTypeLabel } from '../utils/formatters';
import type { Dayjs } from 'dayjs';

const { Title } = Typography;
const { RangePicker } = DatePicker;

const VisitsPage: React.FC = () => {
  const navigate = useNavigate();
  const [visits, setVisits] = useState<Visit[]>([]);
  const [loading, setLoading] = useState(false);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [dateRange, setDateRange] = useState<[Dayjs | null, Dayjs | null] | null>(null);

  useEffect(() => {
    loadVisits();
  }, [page, dateRange]);

  const loadVisits = async () => {
    setLoading(true);
    try {
      const response = await visitService.getVisits({
        dateFrom: dateRange?.[0]?.format('YYYY-MM-DD') || undefined,
        dateTo: dateRange?.[1]?.format('YYYY-MM-DD') || undefined,
        page,
        pageSize: 15,
      });
      setVisits(response.items);
      setTotalCount(response.totalCount);
    } catch {
      message.error('Ошибка загрузки посещений');
    } finally {
      setLoading(false);
    }
  };

  const columns = [
    {
      title: 'Дата и время',
      dataIndex: 'dateTime',
      key: 'dateTime',
      render: (date: string) => formatDateTime(date),
      sorter: (a: Visit, b: Visit) => new Date(a.dateTime).getTime() - new Date(b.dateTime).getTime(),
    },
    {
      title: 'Клиент',
      key: 'client',
      render: (_: unknown, record: Visit) => (
        <a onClick={() => navigate(`/clients/${record.membership?.clientId}`)}>
          {record.membership?.client?.fullName || '—'}
        </a>
      ),
    },
    {
      title: 'Абонемент',
      key: 'membership',
      render: (_: unknown, record: Visit) =>
        record.membership ? getMembershipTypeLabel(record.membership.type) : '—',
    },
    {
      title: 'Тренер',
      dataIndex: 'trainer',
      key: 'trainer',
      render: (trainer: string | null) => trainer || '—',
    },
  ];

  return (
    <div>
      <Title level={3} style={{ marginBottom: 16 }}>Посещения</Title>

      <Space style={{ marginBottom: 16 }}>
        <RangePicker
          value={dateRange}
          onChange={(dates) => {
            setDateRange(dates as [Dayjs | null, Dayjs | null] | null);
            setPage(1);
          }}
        />
      </Space>

      <Table
        columns={columns}
        dataSource={visits}
        rowKey="id"
        loading={loading}
        pagination={{
          current: page,
          total: totalCount,
          pageSize: 15,
          onChange: setPage,
          showTotal: (total) => `Всего: ${total}`,
        }}
      />
    </div>
  );
};

export default VisitsPage;
