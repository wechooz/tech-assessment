import React, { useState, useEffect } from 'react';
import { Card, Grid, TextInput, Select } from '@mantine/core';
import { IconSearch } from '@tabler/icons-react';
import { WeChoozColors } from '../../theme/colors';
interface ParticipantSearchFiltersProps {
  searchQuery: string;
  onSearchChange: (query: string) => void;
  companyFilter: string;
  onCompanyChange: (company: string) => void;
  sortBy: 'name' | 'email' | 'company' | 'recent';
  onSortChange: (sort: 'name' | 'email' | 'company' | 'recent') => void;
  companies: string[];
}

const inputStyle = {
  input: {
    '&:focus': {
      borderColor: WeChoozColors.primary[400],
      boxShadow: `0 0 0 2px ${WeChoozColors.primary[100]}`,
    },
  },
};
const sortOptions = [
  { value: 'name', label: 'Nom' },
  { value: 'email', label: 'Email' },
  { value: 'company', label: 'Entreprise' },
  { value: 'recent', label: 'Plus récent' },
];
export const ParticipantSearchFilters: React.FC<ParticipantSearchFiltersProps> = ({
  searchQuery,
  onSearchChange,
  companyFilter,
  onCompanyChange,
  sortBy,
  onSortChange,
  companies,
}) => {
  const [internalSearchValue, setInternalSearchValue] = useState(searchQuery);

  useEffect(() => {
    setInternalSearchValue(searchQuery);
  }, [searchQuery]);

  const handleSearchInputChange = (value: string) => {
    setInternalSearchValue(value);

    if (value.length === 0 || value.length >= 3) {
      onSearchChange(value);
    }
  };
  const companyOptions = [
    { value: '', label: 'Toutes les entreprises' },
    ...companies.map(company => ({ value: company, label: company })),
  ];
  return (
    <Card
      padding='lg'
      radius='lg'
      mb='xl'
      style={{
        background: `linear-gradient(135deg, ${WeChoozColors.neutral[50]} 0%, ${WeChoozColors.primary[50]} 100%)`,
        border: `1px solid ${WeChoozColors.primary[200]}`,
      }}
    >
      <Grid>
        <Grid.Col span={6}>
          <TextInput
            placeholder='Rechercher par nom, email ou entreprise... (min. 3 caractères)'
            leftSection={<IconSearch size={16} />}
            value={internalSearchValue}
            onChange={e => handleSearchInputChange(e.target.value)}
            size='md'
            radius='md'
            styles={{
              ...inputStyle,
              input: {
                ...inputStyle.input,

                ...(internalSearchValue.length > 0 &&
                  internalSearchValue.length < 3 && {
                    borderColor: WeChoozColors.primary[300],
                    backgroundColor: WeChoozColors.primary[50],
                  }),
              },
            }}
            description={
              internalSearchValue.length > 0 && internalSearchValue.length < 3
                ? `Tapez ${3 - internalSearchValue.length} caractère(s) de plus pour rechercher`
                : undefined
            }
          />
        </Grid.Col>
        <Grid.Col span={3}>
          <Select
            placeholder='Filtrer par entreprise'
            data={companyOptions}
            value={companyFilter}
            onChange={value => onCompanyChange(value || '')}
            size='md'
            radius='md'
            styles={inputStyle}
          />
        </Grid.Col>
        <Grid.Col span={3}>
          <Select
            placeholder='Trier par'
            data={sortOptions}
            value={sortBy}
            onChange={value => onSortChange(value as 'name' | 'email' | 'company' | 'recent')}
            size='md'
            radius='md'
            styles={inputStyle}
          />
        </Grid.Col>
      </Grid>
    </Card>
  );
};
