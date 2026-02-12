'use client';

import { useState } from 'react';
import { Box, Toolbar } from '@mui/material';
import SideMainBar from './SideMainBar'; // Import จากไฟล์ SideMainBar.tsx
import TopMainBar from './TopMainBar'; // Import จากไฟล์ TopMainBar.tsx

const DRAWER_WIDTH = 280;

export default function LayoutMainBar({
  children,
}: {
  children: React.ReactNode;
}) {
  const [mobileOpen, setMobileOpen] = useState(false);
  // const [isSidebarOpen, setIsSidebarOpen] = useState(true); // ใช้สำหรับ Desktop (ถ้าอนาคตอยากทำปุ่มย่อเมนู)

  const handleDrawerToggle = () => {
    setMobileOpen(!mobileOpen);
  };

  return (
    <Box sx={{ display: 'flex' }}>
      {/* ส่วนหัวด้านบน */}
      <TopMainBar
        onSidebarOpen={handleDrawerToggle}
        drawerWidth={DRAWER_WIDTH}
      />

      {/* เมนูด้านข้าง */}
      <SideMainBar
        mobileOpen={mobileOpen}
        onDrawerToggle={handleDrawerToggle}
        drawerWidth={DRAWER_WIDTH}
      />

      {/* พื้นที่แสดงเนื้อหาหลัก */}
      <Box
        id="main-content"
        component="main"
        sx={{
          flexGrow: 1,
          p: 3,
          width: { sm: `calc(100% - ${DRAWER_WIDTH}px)` },
          minHeight: '100vh',
          // ใช้สี background.default เพื่อให้เปลี่ยนตาม Theme (Dark/Light)
          backgroundColor: 'background.default',
          transition: 'width 0.2s ease-in-out',
        }}
      >
        <Toolbar /> {/* ดันเนื้อหาลงมาไม่ให้โดน TopBar บัง */}
        {children}
      </Box>
    </Box>
  );
}
