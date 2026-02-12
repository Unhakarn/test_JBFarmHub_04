'use client';

import { Box, Drawer } from '@mui/material';
import SideMenu from './SideMenu';

interface SideMainBarProps {
  mobileOpen: boolean;
  onDrawerToggle: () => void;
  drawerWidth: number;
}

export default function SideMainBar({
  mobileOpen,
  onDrawerToggle,
  drawerWidth,
}: SideMainBarProps) {
  return (
    <Box
      component="nav"
      sx={{ width: { sm: drawerWidth }, flexShrink: { sm: 0 } }}
      aria-label="mailbox folders"
    >
      {/* Mobile Drawer (แบบชั่วคราว - ปิดได้) */}
      <Drawer
        variant="temporary"
        open={mobileOpen}
        onClose={onDrawerToggle}
        ModalProps={{ keepMounted: true }}
        sx={{
          display: { xs: 'block', sm: 'none' },
          '& .MuiDrawer-paper': {
            boxSizing: 'border-box',
            width: drawerWidth,
            bgcolor: 'background.paper',
            backgroundImage: 'none',
          },
        }}
      >
        {/* ส่ง onDrawerToggle ไปเพื่อให้กดเมนูแล้ว Drawer หุบ (เฉพาะมือถือ) */}
        <SideMenu onClose={onDrawerToggle} />
      </Drawer>

      {/* Desktop Drawer (แบบถาวร - เปิดตลอด) */}
      <Drawer
        variant="permanent"
        sx={{
          display: { xs: 'none', sm: 'block' },
          '& .MuiDrawer-paper': {
            boxSizing: 'border-box',
            width: drawerWidth,
            borderRight: '1px solid',
            borderColor: 'divider',
            bgcolor: 'background.paper',
            backgroundImage: 'none',
          },
        }}
        open
      >
        {/* Desktop ไม่ต้องส่ง onClose เพราะมันเปิดค้างตลอด */}
        <SideMenu />
      </Drawer>
    </Box>
  );
}
