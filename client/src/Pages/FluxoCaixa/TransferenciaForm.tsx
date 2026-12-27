import React, { useEffect, useState } from "react";
import type { FormProps } from "antd";
import { Button, DatePicker, Form, Input, Select, Space, Tooltip, notification } from "antd";
import { CalendarOutlined, ClearOutlined } from "@ant-design/icons";
import { NumericFormat } from "react-number-format";
import dayjs from "dayjs";
import { useConta } from "../../contexts/ContaContext";
import { ContaType } from "../../Types/ContaType";
import { TransferenciaContaType } from "../../Types/FluxoCaixaType";
import { CreateTransferencia } from "../../services/FluxoCaixaService";

interface TransferenciaFormProps {
  onClose: () => void;
}

const TransferenciaForm: React.FC<TransferenciaFormProps> = ({ onClose }) => {
  const [form] = Form.useForm<TransferenciaContaType>();
  const { getAll } = useConta();
  const [contas, setContas] = useState<ContaType[]>([]);

  useEffect(() => {
    const fetchContas = async () => {
      setContas(await getAll());
    };
    fetchContas();
    form.setFieldsValue({ data: dayjs() } as never);
  }, [form, getAll]);

  const onSubmit: FormProps<TransferenciaContaType>["onFinish"] = async (values) => {
    try {
      await CreateTransferencia({
        ...values,
        data: dayjs(values.data).format("YYYY-MM-DD"),
        valor: parseFloat(String(values.valor).replace(/\./g, "").replace(",", ".")),
      });
      notification.success({
        message: "Sucesso",
        description: "Transferência registrada com sucesso",
      });
      form.resetFields();
      onClose();
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao registrar transferência!",
      });
    }
  };

  return (
    <Form form={form} layout="vertical" onFinish={onSubmit} autoComplete="off">
      <Form.Item<TransferenciaContaType>
        label="Conta de origem"
        name="idContaOrigem"
        rules={[{ required: true, message: "Selecione a conta de origem!" }]}
      >
        <Select placeholder="Selecione a conta de origem">
          {contas.map((conta) => (
            <Select.Option key={conta.id} value={conta.id}>
              {conta.descricao}
            </Select.Option>
          ))}
        </Select>
      </Form.Item>

      <Form.Item<TransferenciaContaType>
        label="Conta de destino"
        name="idContaDestino"
        rules={[{ required: true, message: "Selecione a conta de destino!" }]}
      >
        <Select placeholder="Selecione a conta de destino">
          {contas.map((conta) => (
            <Select.Option key={conta.id} value={conta.id}>
              {conta.descricao}
            </Select.Option>
          ))}
        </Select>
      </Form.Item>

      <Form.Item<TransferenciaContaType> label="Data" name="data" rules={[{ required: true, message: "Informe a data!" }]}>
        <DatePicker style={{ width: "100%" }} format="DD/MM/YYYY" suffixIcon={<CalendarOutlined style={{ color: "#621d7e" }} />} />
      </Form.Item>

      <Form.Item<TransferenciaContaType> label="Valor" name="valor" rules={[{ required: true, message: "Informe o valor!" }]}>
        <NumericFormat
          customInput={Input}
          thousandSeparator="."
          decimalSeparator=","
          fixedDecimalScale={true}
          decimalScale={2}
          allowNegative={false}
          inputMode="decimal"
          placeholder="R$ 0,00"
        />
      </Form.Item>

      <Form.Item<TransferenciaContaType> label="Descrição" name="descricao" rules={[{ required: true, message: "Informe a descrição!" }]}>
        <Input placeholder="Descrição da transferência" />
      </Form.Item>

      <Form.Item>
        <Space style={{ display: "flex", justifyContent: "flex-end" }}>
          <Tooltip title="Limpar campos">
            <Button icon={<ClearOutlined />} onClick={() => form.resetFields()} />
          </Tooltip>
          <Button type="primary" htmlType="submit">
            Salvar
          </Button>
        </Space>
      </Form.Item>
    </Form>
  );
};

export default TransferenciaForm;
