import en from './en';
import pt from './pt';

export type LocaleType = Record<string, string>;
export type LocaleNamespace = Record<string, LocaleType>;
export type Languages = 'en' | 'pt';

type Locales = Record<Languages, LocaleNamespace>;

export const locales: Locales = {
  en,
  pt
};

export const defaultLocale: Languages = 'en';

export default locales;
