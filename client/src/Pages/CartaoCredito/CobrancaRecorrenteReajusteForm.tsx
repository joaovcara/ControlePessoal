import React, { useEffect } from "react";
import type { FormProps } from "antd";
import { Button, DatePicker, Form, Input, Space, Typography } from "antd";
import { CalendarOutlined } from "@ant-design/icons";
import { NumericFormat } from "react-number-format";
import dayjs from "dayjs";
import { CobrancaRecorrenteCartaoType } from "../../Types/CartaoCreditoType";
import { useCartaoCredito } from "../../contexts/CartaoCreditoContext";

const { Text } = Typography;

interface CobrancaRecorrenteReajusteFormProps {
  cobranca: CobrancaRecorrenteCartaoType;
  onClose: () => void;
}

interface ReajusteFormValues {
  valor: string;
  competencia: dayjs.Dayjs;
}

const CobrancaRecorrenteReajusteForm: React.FC<CobrancaRecorrenteReajusteFormProps> = ({ cobranca, onClose }) => {
  const [form] = Form.useForm<ReajusteFormValues>();
  const { reajustarCobrancaRecorrente } = useCartaoCredito();

  useEffect(() => {
    form.setFieldsValue({
      valor: Number(cobranca.valor ?? 0).toFixed(2).replace(".", ","),
      competencia: dayjs(),
    });
  }, [cobranca, form]);

  const onSubmit: FormProps<ReajusteFormValues>["onFinish"] = async (values) => {
    if (!cobranca.id) return;

    const success = await reajustarCobrancaRecorrente(cobranca.id, {
      valor: parseFloat(String(values.valor ?? "0").replace(/\./g, "").replace(",", ".")) || 0,
      competencia: dayjs(values.competencia).startOf("month").format("YYYY-MM-DD"),
    });

    if (success) {
      form.resetFields();
      onClose();
    }
  };

  return (
    <Form form={form} layout="vertical" onFinish={onSubmit} autoComplete="off">
      <Text type="secondary">
        O novo valor vale a partir da competência escolhida. Faturas anteriores mantêm o valor antigo.
      </Text>

      <Form.Item
        label="Novo valor"
        name="valor"
        rules={[{ required: true, message: "Informe o novo valor!" }]}
        style={{ marginTop: 16 }}
      >
        <NumericFormat
          customInput={Input}
          thousandSeparator="."
          decimalSeparator=","
          fixedDecimalScale
          decimalScale={2}
          allowNegative={false}
          inputMode="decimal"
          placeholder="R$ 0,00"
        />
      </Form.Item>

      <Form.Item
        label="A partir de"
        name="competencia"
        rules={[{ required: true, message: "Informe o mês do reajuste!" }]}
      >
        <DatePicker
          picker="month"
          style={{ width: "100%" }}
          format="MM/YYYY"
          suffixIcon={<CalendarOutlined style={{ color: "#621d7e" }} />}
        />
      </Form.Item>

      <Form.Item>
        <Space style={{ display: "flex", justifyContent: "flex-end", width: "100%" }}>
          <Button type="primary" htmlType="submit">
            Reajustar
          </Button>
        </Space>
      </Form.Item>
    </Form>
  );
};

export default CobrancaRecorrenteReajusteForm;
