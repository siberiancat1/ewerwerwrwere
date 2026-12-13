import { Tag } from 'antd';
import { MembershipStatus, ClientStatus } from '../types';

export const getMembershipStatusTag = (status: MembershipStatus) => {
  const config: Record<MembershipStatus, { color: string; text: string }> = {
    [MembershipStatus.Active]: { color: 'green', text: 'Активен' },
    [MembershipStatus.Expired]: { color: 'red', text: 'Просрочен' },
    [MembershipStatus.Completed]: { color: 'default', text: 'Завершён' },
    [MembershipStatus.Frozen]: { color: 'blue', text: 'Заморожен' },
  };
  const { color, text } = config[status];
  return <Tag color={color}>{text}</Tag>;
};

export const getClientStatusTag = (status: ClientStatus) => {
  const config: Record<ClientStatus, { color: string; text: string }> = {
    [ClientStatus.Active]: { color: 'green', text: 'Активен' },
    [ClientStatus.Inactive]: { color: 'default', text: 'Неактивен' },
    [ClientStatus.Blocked]: { color: 'red', text: 'Заблокирован' },
  };
  const { color, text } = config[status];
  return <Tag color={color}>{text}</Tag>;
};

export const getMembershipTypeLabel = (type: string) => {
  const labels: Record<string, string> = {
    Monthly: 'Месячный',
    Quarterly: 'Квартальный',
    HalfYearly: 'Полугодовой',
    Yearly: 'Годовой',
    Single: 'Разовый',
  };
  return labels[type] || type;
};

export const formatDate = (date: string) => {
  return new Date(date).toLocaleDateString('ru-RU', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
  });
};

export const formatDateTime = (date: string) => {
  return new Date(date).toLocaleString('ru-RU', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  });
};
