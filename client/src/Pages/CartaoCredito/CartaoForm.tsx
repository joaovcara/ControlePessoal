import React, { useEffect, useState } from "react";
import type { FormProps } from "antd";
import { Button, Checkbox, Form, Input, InputNumber, Select, Space, Tooltip, Typography } from "antd";
import { ClearOutlined } from "@ant-design/icons";
import { NumericFormat } from "react-number-format";
import { CartaoCreditoType } from "../../Types/CartaoCreditoType";
import { useCartaoCredito } from "../../contexts/CartaoCreditoContext";
import { useConta } from "../../contexts/ContaContext";
import { BancoType } from "../../Types/BancoType";
import { ContaType } from "../../Types/ContaType";

const { Text } = Typography;

interface CartaoFormProps {
  onClose: () => void;
  initialValues?: CartaoCreditoType;
}

const CartaoForm: React.FC<CartaoFormProps> = ({ onClose, initialValues }) => {
  const [form] = Form.useForm<CartaoCreditoType>();
  const { createCartao, updateCartao } = useCartaoCredito();
  const { getBancos, getAll: getContas } = useConta();
  const [bancos, setBancos] = useState<BancoType[]>([]);
  const [contas, setContas] = useState<ContaType[]>([]);

  useEffect(() => {
    const fetchDados = async () => {
      setBancos(await getBancos());
      setContas(await getContas());
    };
    fetchDados();
  }, [getBancos, getContas]);

  useEffect(() => {
    if (initialValues) {
      form.setFieldsValue({
        ...initialValues,
        limite: Number(initialValues.limite ?? 0).toFixed(2).replace(".", ","),
      } as never);
    } else {
      form.resetFields();
      form.setFieldsValue({
        limite: "0,00",
        diaFechamento: 10,
        diaVencimento: 17,
        ativo: true,
      } as never);
    }
  }, [initialValues, form]);

  const onSubmit: FormProps<CartaoCreditoType>["onFinish"] = async (values) => {
    const processedValues = {
      ...values,
      id: initialValues?.id,
      limite: parseFloat(String(values.limite ?? "0").replace(/\./g, "").replace(",", ".")) || 0,
      idBanco: values.idBanco || null,
      idContaPagamento: values.idContaPagamento || null,
    };

    const success = initialValues ? await updateCartao(processedValues) : await createCartao(processedValues);
    if (success) {
      form.resetFields();
      onClose();
    }
  };

  return (
    <Form form={form} layout="vertical" onFinish={onSubmit} autoComplete="off">
      <Form.Item<CartaoCreditoType> label="Descrição" name="descricao" rules={[{ required: true, message: "Digite a descrição!" }]}>
        <Input placeholder="Nome do cartão" />
      </Form.Item>

      <Form.Item<CartaoCreditoType> label="Banco" name="idBanco">
        <Select allowClear placeholder="Selecione um banco">
          {bancos.map((banco) => (
            <Select.Option key={banco.id} value={banco.id}>
              {banco.descricao}
            </Select.Option>
          ))}
        </Select>
      </Form.Item>

      <Form.Item<CartaoCreditoType> label="Limite" name="limite" rules={[{ required: true, message: "Informe o limite!" }]}>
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

      <Form.Item<CartaoCreditoType>
        label="Dia de fechamento"
        name="diaFechamento"
        rules={[{ required: true, message: "Informe o dia de fechamento!" }]}
      >
        <InputNumber min={1} max={28} style={{ width: "100%" }} />
      </Form.Item>

      <Form.Item<CartaoCreditoType>
        label="Dia de vencimento"
        name="diaVencimento"
        rules={[{ required: true, message: "Informe o dia de vencimento!" }]}
      >
        <InputNumber min={1} max={28} style={{ width: "100%" }} />
      </Form.Item>

      <Form.Item<CartaoCreditoType> label="Conta para pagamento" name="idContaPagamento">
        <Select allowClear placeholder="Conta padrão para pagar a fatura">
          {contas.map((conta) => (
            <Select.Option key={conta.id} value={conta.id}>
              {conta.descricao}
            </Select.Option>
          ))}
        </Select>
      </Form.Item>

      {initialValues && (
        <Form.Item<CartaoCreditoType> name="ativo" valuePropName="checked">
          <Checkbox>Cartão ativo</Checkbox>
        </Form.Item>
      )}

      <Form.Item>
        <Space style={{ display: "flex", justifyContent: "space-between", width: "100%" }}>
          <Text type="secondary">ID: {initialValues?.id}</Text>
          <Space>
            <Tooltip title="Limpar campos">
              <Button icon={<ClearOutlined />} onClick={() => form.resetFields()} />
            </Tooltip>
            <Button type="primary" htmlType="submit">
              Salvar
            </Button>
          </Space>
        </Space>
      </Form.Item>
    </Form>
  );
};

export default CartaoForm;
