import React, { useEffect, useState } from "react";
import type { FormProps } from "antd";
import { Button, DatePicker, Form, Input, Select, Space, Tooltip } from "antd";
import { CalendarOutlined, ClearOutlined } from "@ant-design/icons";
import { NumericFormat } from "react-number-format";
import dayjs from "dayjs";
import { useConta } from "../../contexts/ContaContext";
import { ContaType } from "../../Types/ContaType";
import { AjusteContaType } from "../../Types/FluxoCaixaType";
import { CreateAjuste } from "../../services/FluxoCaixaService";
import { notification } from "antd";

interface AjusteFormProps {
  onClose: () => void;
}

const AjusteForm: React.FC<AjusteFormProps> = ({ onClose }) => {
  const [form] = Form.useForm<AjusteContaType>();
  const { getAll } = useConta();
  const [contas, setContas] = useState<ContaType[]>([]);

  useEffect(() => {
    const fetchContas = async () => {
      setContas(await getAll());
    };
    fetchContas();
    form.setFieldsValue({ data: dayjs(), tipo: "Entrada" } as never);
  }, [form, getAll]);

  const onSubmit: FormProps<AjusteContaType>["onFinish"] = async (values) => {
    try {
      await CreateAjuste({
        ...values,
        data: dayjs(values.data).format("YYYY-MM-DD"),
        valor: parseFloat(String(values.valor).replace(/\./g, "").replace(",", ".")),
      });
      notification.success({
        message: "Sucesso",
        description: "Ajuste registrado com sucesso",
      });
      form.resetFields();
      onClose();
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao registrar ajuste!",
      });
    }
  };

  return (
    <Form form={form} layout="vertical" onFinish={onSubmit} autoComplete="off">
      <Form.Item<AjusteContaType> label="Conta" name="idConta" rules={[{ required: true, message: "Selecione a conta!" }]}>
        <Select placeholder="Selecione a conta">
          {contas.map((conta) => (
            <Select.Option key={conta.id} value={conta.id}>
              {conta.descricao}
            </Select.Option>
          ))}
        </Select>
      </Form.Item>

      <Form.Item<AjusteContaType> label="Tipo" name="tipo" rules={[{ required: true, message: "Selecione o tipo!" }]}>
        <Select>
          <Select.Option value="Entrada">Entrada</Select.Option>
          <Select.Option value="Saida">Saída</Select.Option>
        </Select>
      </Form.Item>

      <Form.Item<AjusteContaType> label="Data" name="data" rules={[{ required: true, message: "Informe a data!" }]}>
        <DatePicker style={{ width: "100%" }} format="DD/MM/YYYY" suffixIcon={<CalendarOutlined style={{ color: "#621d7e" }} />} />
      </Form.Item>

      <Form.Item<AjusteContaType> label="Valor" name="valor" rules={[{ required: true, message: "Informe o valor!" }]}>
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

      <Form.Item<AjusteContaType> label="Descrição" name="descricao" rules={[{ required: true, message: "Informe a descrição!" }]}>
        <Input placeholder="Descrição do ajuste" />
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

export default AjusteForm;
