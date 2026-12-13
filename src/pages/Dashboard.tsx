import { useEffect, useState } from 'react';
import { Card, Col, Row, Statistic, Typography } from 'antd';
import {
  TeamOutlined,
  IdcardOutlined,
  CalendarOutlined,
  CheckCircleOutlined,
} from '@ant-design/icons';
import { clientService } from '../services/clientService';
import { membershipService } from '../services/membershipService';
import { visitService } from '../services/visitService';
import { ClientStatus, MembershipStatus } from '../types';

const { Title } = Typography;

const Dashboard: React.FC = () => {
  const [stats, setStats] = useState({
    totalClients: 0,
    activeClients: 0,
    activeMemberships: 0,
    todayVisits: 0,
  });

  useEffect(() => {
    loadStats();
  }, []);

  const loadStats = async () => {
    try {
      const [allClients, activeMemberships, todayVisits] = await Promise.all([
        clientService.getClients({ page: 1, pageSize: 1 }),
        membershipService.getMemberships({ status: MembershipStatus.Active, page: 1, pageSize: 1 }),
        visitService.getVisits({
          dateFrom: new Date().toISOString().split('T')[0],
          dateTo: new Date().toISOString().split('T')[0],
          page: 1,
          pageSize: 1,
        }),
      ]);

      const activeClients = await clientService.getClients({
        status: ClientStatus.Active,
        page: 1,
        pageSize: 1,
      });

      setStats({
        totalClients: allClients.totalCount,
        activeClients: activeClients.totalCount,
        activeMemberships: activeMemberships.totalCount,
        todayVisits: todayVisits.totalCount,
      });
    } catch {
      // Stats will remain 0
    }
  };

  return (
    <div>
      <Title level={3} className="page-header">
        Дашборд
      </Title>
      <Row gutter={[16, 16]}>
        <Col xs={24} sm={12} lg={6}>
          <Card>
            <Statistic
              title="Всего клиентов"
              value={stats.totalClients}
              prefix={<TeamOutlined />}
              valueStyle={{ color: '#1890ff' }}
            />
          </Card>
        </Col>
        <Col xs={24} sm={12} lg={6}>
          <Card>
            <Statistic
              title="Активных клиентов"
              value={stats.activeClients}
              prefix={<CheckCircleOutlined />}
              valueStyle={{ color: '#52c41a' }}
            />
          </Card>
        </Col>
        <Col xs={24} sm={12} lg={6}>
          <Card>
            <Statistic
              title="Активных абонементов"
              value={stats.activeMemberships}
              prefix={<IdcardOutlined />}
              valueStyle={{ color: '#722ed1' }}
            />
          </Card>
        </Col>
        <Col xs={24} sm={12} lg={6}>
          <Card>
            <Statistic
              title="Посещений сегодня"
              value={stats.todayVisits}
              prefix={<CalendarOutlined />}
              valueStyle={{ color: '#fa8c16' }}
            />
          </Card>
        </Col>
      </Row>
    </div>
  );
};

export default Dashboard;
