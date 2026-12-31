import React, { useMemo } from "react";
import { Select } from "antd";
import type { SelectProps } from "antd";
import { CategoriaType } from "../../Types/CategoriaType";

interface CategoriaSelectProps extends Omit<SelectProps<number>, "options" | "showSearch" | "optionFilterProp" | "filterOption"> {
  categorias: CategoriaType[];
}

const normalizarTexto = (texto: string) =>
  texto
    .normalize("NFD")
    .replace(/[\u0300-\u036f]/g, "")
    .toLowerCase();

const CategoriaSelect: React.FC<CategoriaSelectProps> = ({ categorias, placeholder = "Selecione uma categoria", ...props }) => {
  const options = useMemo(
    () =>
      [...categorias]
        .sort((a, b) => a.descricao.localeCompare(b.descricao, "pt-BR", { sensitivity: "base" }))
        .map((categoria) => ({
          value: categoria.id as number,
          label: categoria.descricao,
        })),
    [categorias]
  );

  return (
    <Select<number>
      showSearch
      placeholder={placeholder}
      optionFilterProp="label"
      filterOption={(input, option) => normalizarTexto(String(option?.label ?? "")).includes(normalizarTexto(input))}
      options={options}
      {...props}
    />
  );
};

export default CategoriaSelect;
