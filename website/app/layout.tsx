import type { Metadata } from 'next';
import { Provider } from '@/components/provider';
import './global.css';

export const metadata: Metadata = {
  metadataBase: new URL('https://ruchirchawdhry.github.io/FluentX/'),
  title: {
    default: 'FluentX · Windows UI for WPF and WinUI 3',
    template: '%s · FluentX',
  },
  description:
    'Practical documentation for FluentX title bars, command search, tabs, quick actions and layout diagnostics on WPF and WinUI 3.',
  icons: {
    icon: new URL('icon.svg', 'https://ruchirchawdhry.github.io/FluentX/'),
  },
};

export default function Layout({ children }: { children: React.ReactNode }) {
  return (
    <html lang="en" suppressHydrationWarning>
      <body className="flex min-h-screen flex-col">
        <Provider>{children}</Provider>
      </body>
    </html>
  );
}
