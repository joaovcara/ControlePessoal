import React, { useEffect, useState } from "react";
import type { FormProps } from "antd";
import { Button, DatePicker, Form, Input, InputNumber, Select, Space, Tooltip, Typography } from "antd";
import { CalendarOutlined, ClearOutlined } from "@ant-design/icons";
import dayjs from "dayjs";
import { NumericFormat } from "react-number-format";
import { DespesaFixaType } from "../../Types/DespesaFixaType";
import { CategoriaType } from "../../Types/CategoriaType";
import { useDespesaFixa } from "../../contexts/DespesaFixaContext";
import { useCategoria } from "../../contexts/CategoriaContext";

const { Text } = Typography;

interface DespesaFixaFormProps {
  onClose: () => void;
  initialValues?: DespesaFixaType;
}

const DespesaFixaForm: React.FC<DespesaFixaFormProps> = ({ onClose, initialValues }) => {
  const [form] = Form.useForm<DespesaFixaType>();
  const { create, update } = useDespesaFixa();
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
        valor: initialValues.valor.toFixed(2).replace(".", ","),
      } as never);
    } else {
      form.resetFields();
      form.setFieldsValue({
        dataInicio: dayjs(),
        diaVencimento: 10,
      } as never);
    }
  }, [initialValues, form]);

  const onSubmit: FormProps<DespesaFixaType>["onFinish"] = async (values) => {
    const dataInicio = values.dataInicio
      ? dayjs(values.dataInicio).startOf("month").format("YYYY-MM-DD")
      : dayjs().startOf("month").format("YYYY-MM-DD");

    const processedValues: DespesaFixaType = {
      ...values,
      id: initialValues?.id,
      valor: parseFloat(values.valor.toString().replace(/\./g, "").replace(",", ".")),
      dataInicio,
      ativo: initialValues?.ativo ?? true,
    };

    const success = initialValues ? await update(processedValues) : await create(processedValues);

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

      <Form.Item<DespesaFixaType>
        label="Descrição"
        name="descricao"
        rules={[{ required: true, message: "Digite a descrição!" }]}
      >
        <Input placeholder="Descrição" />
      </Form.Item>

      <Form.Item<DespesaFixaType>
        label="Categoria"
        name="idCategoria"
        rules={[{ required: true, message: "Selecione uma categoria!" }]}
      >
        <Select placeholder="Selecione uma categoria">
          {categorias.map((categoria) => (
            <Select.Option key={categoria.id} value={categoria.id}>
              {categoria.descricao}
            </Select.Option>
          ))}
        </Select>
      </Form.Item>

      <Form.Item<DespesaFixaType>
        label="Valor"
        name="valor"
        rules={[{ required: true, message: "Informe o valor!" }]}
      >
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

      <Form.Item<DespesaFixaType>
        label="Dia de vencimento"
        name="diaVencimento"
        rules={[{ required: true, message: "Informe o dia de vencimento!" }]}
      >
        <InputNumber min={1} max={31} style={{ width: "100%" }} />
      </Form.Item>

      <Form.Item<DespesaFixaType>
        label="Início"
        name="dataInicio"
        rules={[{ required: true, message: "Informe o mês de início!" }]}
      >
        <DatePicker
          picker="month"
          style={{ width: "100%" }}
          format="MM/YYYY"
          suffixIcon={<CalendarOutlined style={{ color: "#621d7e" }} />}
        />
      </Form.Item>

      <Form.Item>
        <Space style={{ display: "flex", justifyContent: "space-between", width: "100%" }}>
          <Text type="secondary">ID: {initialValues?.id}</Text>
          <Space>
            <Tooltip title="Limpar campos">
              <Button icon={<ClearOutlined />} onClick={() => form.resetFields()} />
            </Tooltip>
            <Tooltip title="Salvar despesa fixa">
              <Button type="primary" htmlType="submit">
                Salvar
              </Button>
            </Tooltip>
          </Space>
        </Space>
      </Form.Item>
    </Form>
  );
};

export default DespesaFixaForm;
