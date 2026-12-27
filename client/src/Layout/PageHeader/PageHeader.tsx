import type { ReactNode } from "react";
import { Typography } from "antd";

const { Title } = Typography;

interface PageHeaderProps {
  title: ReactNode;
  icon?: ReactNode;
  extra?: ReactNode;
}

export default function PageHeader({ title, icon, extra }: PageHeaderProps) {
  return (
    <div className="page-header">
      <Title level={4} className="page-heading">
        {icon ? <span className="page-heading-icon">{icon}</span> : null}
        <span className="page-heading-title">{title}</span>
      </Title>
      {extra ? <div className="page-header-extra">{extra}</div> : null}
    </div>
  );
}
