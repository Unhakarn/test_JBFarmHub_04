import ThemeContext from '@/contexts/ThemeContext';
import type { Metadata } from 'next';
import { Kanit } from 'next/font/google'; // โหลดฟอนต์ Kanit

const kanit = Kanit({
  weight: ['300', '400', '500', '600', '700'],
  subsets: ['thai', 'latin'],
  display: 'swap',
});

export const metadata: Metadata = {
  title: 'ระบบจัดการฟาร์มหมู',
  description: 'Smart Pig Farm Management System',
};

export default function RootLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return (
    <html lang="th">
      <body className={kanit.className}>
        <ThemeContext>{children}</ThemeContext>
      </body>
    </html>
  );
}
