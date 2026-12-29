import { Button, DatePicker } from "antd";
import { CalendarOutlined, LeftOutlined, RightOutlined } from "@ant-design/icons";
import type { Dayjs } from "dayjs";

interface MonthNavProps {
  value: Dayjs;
  onChange: (value: Dayjs) => void;
}

const formatMonth = (date: Dayjs) => {
  const monthName = date.format("MMMM/YYYY");
  return monthName.charAt(0).toUpperCase() + monthName.slice(1).toLowerCase();
};

export default function MonthNav({ value, onChange }: MonthNavProps) {
  return (
    <div className="month-nav">
      <Button
        className="month-nav-btn"
        icon={<LeftOutlined />}
        onClick={() => onChange(value.subtract(1, "month"))}
        aria-label="Mês anterior"
      />
      <DatePicker
        className="month-picker"
        picker="month"
        value={value}
        onChange={(date) => date && onChange(date)}
        format={formatMonth}
        allowClear={false}
        suffixIcon={<CalendarOutlined />}
      />
      <Button
        className="month-nav-btn"
        icon={<RightOutlined />}
        onClick={() => onChange(value.add(1, "month"))}
        aria-label="Próximo mês"
      />
    </div>
  );
}
