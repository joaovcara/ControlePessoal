import React, { useEffect, useState } from "react";
import type { FormProps } from "antd";
import { Button, DatePicker, Form, Input, InputNumber, Select, Space, Tooltip, Typography } from "antd";
import { CalendarOutlined, ClearOutlined } from "@ant-design/icons";
import { NumericFormat } from "react-number-format";
import dayjs from "dayjs";
import { CobrancaRecorrenteCartaoType } from "../../Types/CartaoCreditoType";
import { CategoriaType } from "../../Types/CategoriaType";
import { useCartaoCredito } from "../../contexts/CartaoCreditoContext";
import { useCategoria } from "../../contexts/CategoriaContext";

const { Text } = Typography;

interface CobrancaRecorrenteFormProps {
  idCartao: number;
  onClose: () => void;
  initialValues?: CobrancaRecorrenteCartaoType;
}

const CobrancaRecorrenteForm: React.FC<CobrancaRecorrenteFormProps> = ({ idCartao, onClose, initialValues }) => {
  const [form] = Form.useForm<CobrancaRecorrenteCartaoType>();
  const { createCobrancaRecorrente, updateCobrancaRecorrente } = useCartaoCredito();
  const { getAllByTipoReceitaDespesa } = useCategoria();
  const [categorias, setCategorias] = useState<CategoriaType[]>([]);

  useEffect(() => {
    const fetchCategorias = async () => {
      const categoriasDespesa = await getAllByTipoReceitaDespesa("Despesa");
      setCategorias(categoriasDespesa.filter((categoria) => categoria.ativo));
    };
    fetchCategorias();
  }, [getAllByTipoReceitaDespesa]);

  useEffect(() => {
    if (initialValues) {
      form.setFieldsValue({
        ...initialValues,
        dataInicio: initialValues.dataInicio ? dayjs(initialValues.dataInicio) : dayjs(),
        valor: Number(initialValues.valor ?? 0).toFixed(2).replace(".", ","),
      } as never);
    } else {
      form.resetFields();
      form.setFieldsValue({
        dataInicio: dayjs(),
        diaCobranca: 10,
      } as never);
    }
  }, [initialValues, form]);

  const onSubmit: FormProps<CobrancaRecorrenteCartaoType>["onFinish"] = async (values) => {
    const processedValues: CobrancaRecorrenteCartaoType = {
      ...values,
      id: initialValues?.id,
      idCartao,
      dataInicio: values.dataInicio
        ? dayjs(values.dataInicio).startOf("month").format("YYYY-MM-DD")
        : dayjs().startOf("month").format("YYYY-MM-DD"),
      valor: parseFloat(String(values.valor ?? "0").replace(/\./g, "").replace(",", ".")) || 0,
      ativo: initialValues?.ativo ?? true,
    };

    const success = initialValues
      ? await updateCobrancaRecorrente(processedValues)
      : await createCobrancaRecorrente(processedValues);

    if (success) {
      form.resetFields();
      onClose();
    }
  };

  return (
    <Form form={form} layout="vertical" onFinish={onSubmit} autoComplete="off">
      <Form.Item name="id" hidden>
        <Input />
      </Form.Item>

      <Form.Item<CobrancaRecorrenteCartaoType>
        label="Descrição"
        name="descricao"
        rules={[{ required: true, message: "Informe a descrição!" }]}
      >
        <Input placeholder="Ex.: Streaming, academia, plano" />
      </Form.Item>

      <Form.Item<CobrancaRecorrenteCartaoType>
        label="Categoria"
        name="idCategoria"
        rules={[{ required: true, message: "Selecione a categoria!" }]}
      >
        <Select placeholder="Selecione uma categoria">
          {categorias.map((categoria) => (
            <Select.Option key={categoria.id} value={categoria.id}>
              {categoria.descricao}
            </Select.Option>
          ))}
        </Select>
      </Form.Item>

      <Form.Item<CobrancaRecorrenteCartaoType>
        label="Valor"
        name="valor"
        rules={[{ required: true, message: "Informe o valor!" }]}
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
          disabled={!!initialValues}
        />
      </Form.Item>

      <Form.Item<CobrancaRecorrenteCartaoType>
        label="Dia da cobrança"
        name="diaCobranca"
        rules={[{ required: true, message: "Informe o dia da cobrança!" }]}
      >
        <InputNumber min={1} max={28} style={{ width: "100%" }} />
      </Form.Item>

      <Form.Item<CobrancaRecorrenteCartaoType>
        label="Início"
        name="dataInicio"
        rules={[{ required: true, message: "Informe o mês de início!" }]}
      >
        <DatePicker
          picker="month"
          style={{ width: "100%" }}
          format="MM/YYYY"
          disabled={!!initialValues}
          suffixIcon={<CalendarOutlined style={{ color: "#621d7e" }} />}
        />
      </Form.Item>

      {initialValues && (
        <Text type="secondary">Para alterar o valor, use a ação Reajustar.</Text>
      )}

      <Form.Item>
        <Space style={{ display: "flex", justifyContent: "flex-end", width: "100%", marginTop: 16 }}>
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

export default CobrancaRecorrenteForm;
