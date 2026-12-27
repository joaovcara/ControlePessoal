import React, { useEffect, useState } from "react";
import type { FormProps } from "antd";
import { Button, Col, DatePicker, Form, Input, InputNumber, Row, Select, Space, Switch, Tooltip, Typography } from "antd";
import { CalendarOutlined, ClearOutlined } from "@ant-design/icons";
import { NumericFormat } from "react-number-format";
import dayjs from "dayjs";
import { CompraCartaoType } from "../../Types/CartaoCreditoType";
import { CategoriaType } from "../../Types/CategoriaType";
import { useCartaoCredito } from "../../contexts/CartaoCreditoContext";
import { useCategoria } from "../../contexts/CategoriaContext";

const { Text } = Typography;

interface CompraFormProps {
  idCartao: number;
  onClose: () => void;
  initialValues?: CompraCartaoType;
}

const CompraForm: React.FC<CompraFormProps> = ({ idCartao, onClose, initialValues }) => {
  const [form] = Form.useForm<CompraCartaoType>();
  const { createCompra, updateCompra } = useCartaoCredito();
  const { getAllByTipoReceitaDespesa } = useCategoria();
  const [categorias, setCategorias] = useState<CategoriaType[]>([]);
  const parcelado = Form.useWatch("parcelado", form);
  const quantidadeParcelas = Form.useWatch("quantidadeParcelas", form);
  const valorInformado = Form.useWatch("valorTotal", form);

  useEffect(() => {
    const fetchCategorias = async () => {
      setCategorias(await getAllByTipoReceitaDespesa("Despesa"));
    };
    fetchCategorias();
  }, [getAllByTipoReceitaDespesa]);

  useEffect(() => {
    if (initialValues) {
      form.setFieldsValue({
        ...initialValues,
        dataCompra: initialValues.dataCompra ? dayjs(initialValues.dataCompra) : dayjs(),
        valorTotal: Number(initialValues.valorTotal ?? 0).toFixed(2).replace(".", ","),
        parcelado: (initialValues.quantidadeParcelas ?? 1) > 1,
      } as never);
    } else {
      form.resetFields();
      form.setFieldsValue({
        dataCompra: dayjs(),
        parcelado: false,
        quantidadeParcelas: 2,
      } as never);
    }
  }, [initialValues, form]);

  const onSubmit: FormProps<CompraCartaoType>["onFinish"] = async (values) => {
    const quantidade = values.parcelado ? Number(values.quantidadeParcelas) : 1;
    const processedValues: CompraCartaoType = {
      ...values,
      id: initialValues?.id,
      idCartao,
      dataCompra: dayjs(values.dataCompra).format("YYYY-MM-DD"),
      valorTotal: parseFloat(String(values.valorTotal ?? "0").replace(/\./g, "").replace(",", ".")) || 0,
      quantidadeParcelas: quantidade,
    };

    const success = initialValues ? await updateCompra(processedValues) : await createCompra(processedValues);
    if (success) {
      form.resetFields();
      onClose();
    }
  };

  return (
    <Form form={form} layout="vertical" onFinish={onSubmit} autoComplete="off">
      <Form.Item<CompraCartaoType> label="Data" name="dataCompra" rules={[{ required: true, message: "Informe a data da compra!" }]}>
        <DatePicker
          style={{ width: "100%" }}
          format="DD/MM/YYYY"
          allowClear={false}
          suffixIcon={<CalendarOutlined style={{ color: "#621d7e" }} />}
        />
      </Form.Item>

      <Form.Item<CompraCartaoType> label="Descrição" name="descricao" rules={[{ required: true, message: "Informe a descrição!" }]}>
        <Input placeholder="Descrição da compra" />
      </Form.Item>

      <Form.Item<CompraCartaoType> label="Categoria" name="idCategoria" rules={[{ required: true, message: "Selecione a categoria!" }]}>
        <Select placeholder="Selecione uma categoria">
          {categorias.map((categoria) => (
            <Select.Option key={categoria.id} value={categoria.id}>
              {categoria.descricao}
            </Select.Option>
          ))}
        </Select>
      </Form.Item>

      <Form.Item<CompraCartaoType> label="Valor" name="valorTotal" rules={[{ required: true, message: "Informe o valor!" }]}>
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

      <Form.Item<CompraCartaoType> label="Parcelado" name="parcelado" valuePropName="checked">
        <Switch checkedChildren="Sim" unCheckedChildren="Não" />
      </Form.Item>

      {parcelado && (
        <Row gutter={16}>
          <Col xs={24} md={12}>
            <Form.Item<CompraCartaoType>
              label="Quantidade de parcelas"
              name="quantidadeParcelas"
              rules={[{ required: true, message: "Informe a quantidade de parcelas!" }]}
            >
              <InputNumber min={2} max={60} style={{ width: "100%" }} />
            </Form.Item>
          </Col>
          <Col xs={24} md={12}>
            <Form.Item label="Valor aproximado da parcela">
              <Input readOnly value={calcularValorParcela(valorInformado, quantidadeParcelas)} />
            </Form.Item>
          </Col>
        </Row>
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

const calcularValorParcela = (valor: unknown, quantidadeParcelas: unknown) => {
  const quantidade = Number(quantidadeParcelas);
  const valorTotal = parseFloat(String(valor ?? "0").replace(/\./g, "").replace(",", "."));

  if (!quantidade || quantidade < 2 || Number.isNaN(valorTotal) || valorTotal <= 0) {
    return "";
  }

  return `R$ ${(valorTotal / quantidade).toFixed(2).replace(".", ",")}`;
};

export default CompraForm;
