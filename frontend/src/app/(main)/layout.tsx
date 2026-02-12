import LayoutMainBar from '@/components/layout/LayoutMainBar';
import AuthContext from '@/contexts/AuthContext';

export default function Layout({ children }: { children: React.ReactNode }) {
  return (
    <AuthContext>
      <LayoutMainBar>{children}</LayoutMainBar>
    </AuthContext>
  );
}
