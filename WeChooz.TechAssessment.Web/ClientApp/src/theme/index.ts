export { weChoozTheme } from './theme';
export { WeChoozColors, BrandColors } from './colors';
import { BrandColors } from './colors';

export const getWeChoozGradient = (type: 'primary' | 'accent' | 'background' = 'primary') => {
  const gradients = {
    primary: `linear-gradient(135deg, ${BrandColors.teal} 0%, ${BrandColors.lightTeal} 100%)`,
    accent: `linear-gradient(135deg, ${BrandColors.teal} 0%, ${BrandColors.coral} 100%)`,
    background: `linear-gradient(135deg, ${BrandColors.teal} 0%, ${BrandColors.lightTeal} 50%, ${BrandColors.coral} 100%)`
  };
  return gradients[type];
};
export const getWeChoozShadow = (type: 'primary' | 'hover' = 'primary') => {
  const shadows = {
    primary: '0 4px 20px rgba(45, 125, 142, 0.3)',
    hover: '0 6px 30px rgba(45, 125, 142, 0.4)'
  };
  return shadows[type];
};