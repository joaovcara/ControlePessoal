import React, { useEffect, useState } from "react";
import type { FormProps } from "antd";
import { Button, DatePicker, Form, Input, Select, Space, Tooltip, Typography } from "antd";
import { ClearOutlined } from "@ant-design/icons";
import dayjs from "dayjs";
import { FaturaCartaoType } from "../../Types/CartaoCreditoType";
import { ContaType } from "../../Types/ContaType";
import { useCartaoCredito } from "../../contexts/CartaoCreditoContext";
import { useConta } from "../../contexts/ContaContext";

const { Text } = Typography;

interface FaturaPagarFormProps {
  fatura: FaturaCartaoType;
  onClose: () => void;
}

const FaturaPagarForm: React.FC<FaturaPagarFormProps> = ({ fatura, onClose }) => {
  const [form] = Form.useForm();
  const { pagarFatura } = useCartaoCredito();
  const { getAll } = useConta();
  const [contas, setContas] = useState<ContaType[]>([]);

  useEffect(() => {
    const fetchContas = async () => {
      setContas(await getAll());
    };
    fetchContas();
    form.setFieldsValue({
      dataPagamento: dayjs(),
      idConta: fatura.idContaPagamento,
      valor: `R$ ${fatura.valorTotal.toFixed(2).replace(".", ",")}`,
    });
  }, [fatura, form, getAll]);

  const onSubmit: FormProps["onFinish"] = async (values) => {
    const success = await pagarFatura(fatura.id, {
      dataPagamento: dayjs(values.dataPagamento).format("YYYY-MM-DD"),
      idConta: values.idConta,
    });

    if (success) {
      form.resetFields();
      onClose();
    }
  };

  return (
    <Form form={form} layout="vertical" onFinish={onSubmit} autoComplete="off">
      <Form.Item label="Valor da fatura" name="valor">
        <Input readOnly />
      </Form.Item>

      <Form.Item
        label="Data de pagamento"
        name="dataPagamento"
        rules={[{ required: true, message: "Informe a data de pagamento!" }]}
      >
        <DatePicker style={{ width: "100%" }} format="DD/MM/YYYY" />
      </Form.Item>

      <Form.Item label="Conta" name="idConta" rules={[{ required: true, message: "Selecione a conta!" }]}>
        <Select placeholder="Selecione a conta">
          {contas.map((conta) => (
            <Select.Option key={conta.id} value={conta.id}>
              {conta.descricao}
            </Select.Option>
          ))}
        </Select>
      </Form.Item>

      <Form.Item>
        <Space style={{ display: "flex", justifyContent: "space-between", width: "100%" }}>
          <Text type="secondary">Fatura {fatura.descricaoCartao}</Text>
          <Space>
            <Tooltip title="Limpar campos">
              <Button icon={<ClearOutlined />} onClick={() => form.resetFields()} />
            </Tooltip>
            <Button type="primary" htmlType="submit">
              Pagar
            </Button>
          </Space>
        </Space>
      </Form.Item>
    </Form>
  );
};

export default FaturaPagarForm;
