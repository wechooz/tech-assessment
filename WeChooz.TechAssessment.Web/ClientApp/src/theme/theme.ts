import { createTheme, MantineColorsTuple } from '@mantine/core';
import { WeChoozColors, BrandColors } from './colors';

const tealColors: MantineColorsTuple = [
  WeChoozColors.primary[50],
  WeChoozColors.primary[100],
  WeChoozColors.primary[200],
  WeChoozColors.primary[300],
  WeChoozColors.primary[400],
  WeChoozColors.primary[500],
  WeChoozColors.primary[600],
  WeChoozColors.primary[700],
  WeChoozColors.primary[800],
  WeChoozColors.primary[900]
];
const coralColors: MantineColorsTuple = [
  WeChoozColors.secondary[50],
  WeChoozColors.secondary[100],
  WeChoozColors.secondary[200],
  WeChoozColors.secondary[300],
  WeChoozColors.secondary[400],
  WeChoozColors.secondary[500],
  WeChoozColors.secondary[600],
  WeChoozColors.secondary[700],
  WeChoozColors.secondary[800],
  WeChoozColors.secondary[900]
];
export const weChoozTheme = createTheme({

  primaryColor: 'teal',
  colors: {
    teal: tealColors,
    coral: coralColors,
  },

  fontFamily: 'Inter, -apple-system, BlinkMacSystemFont, Segoe UI, Roboto, sans-serif',
  headings: {
    fontFamily: 'Inter, -apple-system, BlinkMacSystemFont, Segoe UI, Roboto, sans-serif',
    fontWeight: '600',
    sizes: {
      h1: { fontSize: '2.5rem', lineHeight: '1.2' },
      h2: { fontSize: '2rem', lineHeight: '1.3' },
      h3: { fontSize: '1.5rem', lineHeight: '1.4' },
      h4: { fontSize: '1.25rem', lineHeight: '1.4' },
      h5: { fontSize: '1.125rem', lineHeight: '1.5' },
      h6: { fontSize: '1rem', lineHeight: '1.5' }
    }
  },

  defaultRadius: 'md',

  components: {
    Button: {
      defaultProps: {
        radius: 'md',
      },
      styles: {
        root: {
          fontWeight: 600,
          border: 'none',
          transition: 'all 0.2s ease',
          '&:hover': {
            transform: 'translateY(-1px)',
          }
        }
      }
    },
    Paper: {
      defaultProps: {
        radius: 'lg',
        shadow: 'sm',
      }
    },
    Card: {
      defaultProps: {
        radius: 'lg',
        shadow: 'sm',
      },
      styles: {
        root: {
          transition: 'box-shadow 0.2s ease, transform 0.2s ease',
          '&:hover': {
            boxShadow: '0 4px 20px rgba(45, 125, 142, 0.15)',
            transform: 'translateY(-2px)'
          }
        }
      }
    },
    TextInput: {
      styles: {
        input: {
          borderWidth: '2px',
          '&:focus': {
            borderColor: BrandColors.teal,
            boxShadow: `0 0 0 1px ${BrandColors.teal}`,
          }
        }
      }
    },
    PasswordInput: {
      styles: {
        input: {
          borderWidth: '2px',
          '&:focus': {
            borderColor: BrandColors.teal,
            boxShadow: `0 0 0 1px ${BrandColors.teal}`,
          }
        }
      }
    },
    AppShell: {
      styles: {
        header: {
          backgroundColor: 'white',
          borderBottom: `1px solid ${WeChoozColors.neutral[200]}`,
          boxShadow: '0 1px 3px rgba(0, 0, 0, 0.1)'
        },
        navbar: {
          backgroundColor: 'white',
          borderRight: `1px solid ${WeChoozColors.neutral[200]}`
        }
      }
    }
  },

  other: {

    ':root': {
      '--wechooz-teal': BrandColors.teal,
      '--wechooz-coral': BrandColors.coral,
      '--wechooz-light-teal': BrandColors.lightTeal,
      '--wechooz-dark-teal': BrandColors.darkTeal,
      '--wechooz-gradient-primary': `linear-gradient(135deg, ${BrandColors.teal} 0%, ${BrandColors.lightTeal} 100%)`,
      '--wechooz-gradient-accent': `linear-gradient(135deg, ${BrandColors.teal} 0%, ${BrandColors.coral} 100%)`,
      '--wechooz-gradient-background': `linear-gradient(135deg, ${BrandColors.teal} 0%, ${BrandColors.lightTeal} 50%, ${BrandColors.coral} 100%)`,
      '--wechooz-shadow-primary': `0 4px 20px rgba(45, 125, 142, 0.3)`,
      '--wechooz-shadow-hover': `0 6px 30px rgba(45, 125, 142, 0.4)`
    }
  }
});