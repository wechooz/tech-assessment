export const WeChoozColors = {

  primary: {
    50: '#E8F4F6',
    100: '#C1E2E8',
    200: '#96CDD6',
    300: '#6BB8C4',
    400: '#4AA9B6',
    500: '#2D7D8E',
    600: '#267078',
    700: '#1E5A63',
    800: '#16454E',
    900: '#0E3139'
  },

  secondary: {
    50: '#FFE8E8',
    100: '#FFC1C1',
    200: '#FF9999',
    300: '#FF7272',
    400: '#FF6B6B',
    500: '#FF5252',
    600: '#E64747',
    700: '#CC3D3D',
    800: '#B33333',
    900: '#992929'
  },

  supporting: {
    50: '#F0F9FA',
    100: '#D6EDF0',
    200: '#B8E0E5',
    300: '#9AD3DA',
    400: '#7CC5CF',
    500: '#4A9BA0',
    600: '#428B90',
    700: '#3A7B80',
    800: '#326B70',
    900: '#2A5B60'
  },

  neutral: {
    50: '#FAFAFA',
    100: '#F5F5F5',
    200: '#E5E5E5',
    300: '#D4D4D4',
    400: '#A3A3A3',
    500: '#737373',
    600: '#525252',
    700: '#404040',
    800: '#262626',
    900: '#171717'
  },

  semantic: {
    success: '#10B981',
    warning: '#F59E0B',
    error: '#EF4444',
    info: '#3B82F6'
  }
} as const;

export const BrandColors = {
  teal: WeChoozColors.primary[500],
  coral: WeChoozColors.secondary[400],
  lightTeal: WeChoozColors.supporting[500],
  darkTeal: WeChoozColors.primary[700],
  lightCoral: WeChoozColors.secondary[200],
  darkCoral: WeChoozColors.secondary[700]
} as const;