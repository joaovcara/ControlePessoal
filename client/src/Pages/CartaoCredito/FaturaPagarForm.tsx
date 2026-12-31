import React, { useEffect, useState } from "react";
import type { FormProps } from "antd";
import { Button, DatePicker, Form, Input, Select, Space, Tooltip, Typography } from "antd";
import { ClearOutlined } from "@ant-design/icons";
import { NumericFormat } from "react-number-format";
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

const formatCurrencyInput = (value: number) => value.toFixed(2).replace(".", ",");

const parseCurrency = (value: unknown) =>
  parseFloat(String(value ?? "0").replace(/\./g, "").replace(",", ".")) || 0;

const FaturaPagarForm: React.FC<FaturaPagarFormProps> = ({ fatura, onClose }) => {
  const [form] = Form.useForm();
  const { pagarFatura } = useCartaoCredito();
  const { getAll } = useConta();
  const [contas, setContas] = useState<ContaType[]>([]);
  const saldoAberto = fatura.saldoAberto ?? Math.max(0, fatura.valorTotal - (fatura.valorPago ?? 0));

  useEffect(() => {
    const fetchContas = async () => {
      setContas(await getAll());
    };
    fetchContas();
    form.setFieldsValue({
      dataPagamento: dayjs(),
      idConta: fatura.idContaPagamento,
      valor: formatCurrencyInput(saldoAberto),
    });
  }, [fatura, form, getAll, saldoAberto]);

  const onSubmit: FormProps["onFinish"] = async (values) => {
    const valor = parseCurrency(values.valor);
    const success = await pagarFatura(fatura.id, {
      dataPagamento: dayjs(values.dataPagamento).format("YYYY-MM-DD"),
      idConta: values.idConta,
      valor,
    });

    if (success) {
      form.resetFields();
      onClose();
    }
  };

  return (
    <Form form={form} layout="vertical" onFinish={onSubmit} autoComplete="off">
      <Form.Item label="Saldo em aberto">
        <Input readOnly value={`R$ ${formatCurrencyInput(saldoAberto)}`} />
      </Form.Item>

      <Form.Item
        label="Valor do pagamento"
        name="valor"
        rules={[
          { required: true, message: "Informe o valor do pagamento!" },
          {
            validator: async (_, value) => {
              const valor = parseCurrency(value);
              if (valor <= 0) throw new Error("Informe um valor maior que zero!");
              if (valor > saldoAberto) throw new Error("O valor não pode ser maior que o saldo em aberto!");
            },
          },
        ]}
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
