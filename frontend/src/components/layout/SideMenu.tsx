'use client';

import {
  Box,
  List,
  ListItem,
  ListItemButton,
  ListItemIcon,
  ListItemText,
  Toolbar,
  Divider,
  Typography,
} from '@mui/material';
import {
  Description,
  Storage,
  Settings,
  People,
  Dashboard,
  Agriculture,
  RiceBowl,
  LocalHospital,
  EditNote,
  Pets,
  Construction,
  Inventory,
  HomeWork,
  ShoppingCart,
  Notifications,
  Timeline,
  AssignmentTurnedIn,
  Assessment,
} from '@mui/icons-material';
import { usePathname, useRouter } from 'next/navigation';
import { useEffect, useState } from 'react';
import { useTheme, alpha } from '@mui/material/styles';
import { authService, User } from '@/features/auth/services/auth.service';

// --- Menu Configuration ---
const MENU_GROUPS = [
  {
    title: 'การดำเนินงาน',
    path: 'operations',
    items: [
      { text: 'แดชบอร์ด', icon: <Dashboard />, path: '/operations/dashboard' },
      { text: 'บันทึกข้อมูล', icon: <EditNote />, path: '/operations/record' },
      {
        text: 'ข้อมูลรายฟาร์ม',
        icon: <Agriculture />,
        path: '/operations/farm-info',
      },
      { text: 'สต็อกสุกร', icon: <Pets />, path: '/operations/stock' },
      { text: 'การให้อาหาร', icon: <RiceBowl />, path: '/operations/feeding' },
      {
        text: 'สุขภาพ & การรักษา',
        icon: <LocalHospital />,
        path: '/operations/health',
      },
    ],
  },
  {
    title: 'การผลิต & คลัง',
    path: 'production',
    items: [
      {
        text: 'เปิดโรงเรือน',
        icon: <HomeWork />,
        path: '/production/open-house',
      },
      {
        text: 'คลังสินค้า',
        icon: <Inventory />,
        path: '/production/material-stock',
      },
      {
        text: 'ใบขอซื้อวัสดุ',
        icon: <ShoppingCart />,
        path: '/production/purchase-request',
      },
      {
        text: 'โครงการก่อสร้าง',
        icon: <Construction />,
        path: '/production/construction',
      },
    ],
  },
  {
    title: 'รายงาน & อนุมัติ',
    path: 'reports',
    items: [
      { text: 'ศูนย์รวมรายงาน', icon: <Assessment />, path: '/reports/center' },
      {
        text: 'การอนุมัติ',
        icon: <AssignmentTurnedIn />,
        path: '/reports/approvals',
      },
      {
        text: 'วิเคราะห์ข้อมูล',
        icon: <Timeline />,
        path: '/reports/analytics',
      },
      {
        text: 'การแจ้งเตือน',
        icon: <Notifications />,
        path: '/reports/notifications',
      },
    ],
  },
  {
    title: 'ผู้ดูแลระบบ',
    path: 'admin',
    roles: ['Admin'], // แก้เป็นตัวพิมพ์ใหญ่ให้ตรงกับ Database
    items: [
      { text: 'จัดการผู้ใช้งาน', icon: <People />, path: '/admin/users' },
      { text: 'ข้อมูลหลัก', icon: <Storage />, path: '/admin/master-data' },
      { text: 'ระบบเอกสาร', icon: <Description />, path: '/admin/documents' },
      { text: 'ตั้งค่าระบบ', icon: <Settings />, path: '/admin/settings' },
    ],
  },
];

interface SideMenuProps {
  onClose?: () => void; // รับฟังก์ชันปิด Drawer (สำหรับมือถือ)
}

export default function SideMenu({ onClose }: SideMenuProps) {
  const pathname = usePathname();
  const router = useRouter();
  const theme = useTheme();
  const [user, setUser] = useState<User | null>(null);
  const [mounted, setMounted] = useState(false);

  useEffect(() => {
    setMounted(true);
    const currentUser = authService.getUser();
    setUser(currentUser);
  }, []);

  const filteredGroups = MENU_GROUPS.filter((group) => {
    if (!group.roles) return true;
    if (!user || !user.roles) return false;

    // ใช้ some เพื่อเช็คว่า User มีสิทธิ์ใดสิทธิ์หนึ่งใน Group นี้หรือไม่
    return group.roles.some((role) => user.roles.includes(role));
  });

  // ป้องกัน Hydration mismatch
  if (!mounted) return null;

  return (
    <Box
      sx={{
        height: '100%',
        display: 'flex',
        flexDirection: 'column',
        bgcolor: 'background.default',
        color: 'text.primary',
      }}
    >
      {/* 1. Logo Section */}
      <Toolbar sx={{ display: 'flex', alignItems: 'center', px: 3, pt: 1 }}>
        <Box sx={{ display: 'flex', alignItems: 'center', gap: 1.5 }}>
          <Box
            sx={{
              width: 32,
              height: 32,
              bgcolor: 'primary.main',
              borderRadius: 1,
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'center',
              color: 'primary.contrastText',
              fontWeight: 'bold',
              boxShadow: `0 4px 8px ${alpha(theme.palette.primary.main, 0.4)}`,
            }}
          >
            F
          </Box>
          <Box>
            <Typography
              variant="body1"
              color="primary.main"
              fontWeight="800"
              sx={{ lineHeight: 1.1 }}
            >
              FarmHUB
            </Typography>
            <Typography
              variant="caption"
              sx={{
                color: 'text.secondary',
                fontSize: '0.65rem',
                fontWeight: 500,
              }}
            >
              JBF Co., Ltd.
            </Typography>
          </Box>
        </Box>
      </Toolbar>

      {/* 2. Menu List (Scrollable Area) */}
      <Box
        sx={{
          flexGrow: 1,
          overflowY: 'auto',
          mt: 3,
          px: 2,
          // --- Custom Scrollbar CSS (แก้ปัญหา Scrollbar ขาว) ---
          '&::-webkit-scrollbar': { width: '6px' },
          '&::-webkit-scrollbar-track': { backgroundColor: 'transparent' },
          '&::-webkit-scrollbar-thumb': {
            backgroundColor:
              theme.palette.mode === 'dark'
                ? 'rgba(255, 255, 255, 0.2)'
                : 'rgba(0, 0, 0, 0.2)',
            borderRadius: '3px',
          },
          '&::-webkit-scrollbar-thumb:hover': {
            backgroundColor:
              theme.palette.mode === 'dark'
                ? 'rgba(255, 255, 255, 0.3)'
                : 'rgba(0, 0, 0, 0.3)',
          },
          // ------------------------------------------------
        }}
      >
        {filteredGroups.map((group) => (
          <Box key={group.title} sx={{ mb: 4 }}>
            <Typography
              variant="caption"
              sx={{
                px: 2,
                color: 'text.secondary',
                fontWeight: 700,
                mb: 1.5,
                display: 'block',
                fontSize: '0.75rem',
                opacity: 0.8,
                textTransform: 'uppercase',
              }}
            >
              {group.title}
            </Typography>
            <List disablePadding>
              {group.items.map((item) => {
                const isActive =
                  pathname === item.path ||
                  (item.path !== '/' && pathname.startsWith(item.path));
                return (
                  <ListItem key={item.path} disablePadding sx={{ mb: 0.5 }}>
                    <ListItemButton
                      selected={isActive}
                      onClick={() => {
                        router.push(item.path);
                        if (onClose) onClose(); // สั่งปิด Drawer ถ้ารับค่า onClose มา
                      }}
                      sx={{
                        borderRadius: 2,
                        py: 1,
                        px: 2,
                        transition: 'all 0.2s',
                        color: 'text.secondary',
                        '&.Mui-selected': {
                          backgroundColor: alpha(
                            theme.palette.primary.main,
                            0.1,
                          ),
                          color: 'primary.main',
                          '& .MuiListItemIcon-root': { color: 'primary.main' },
                          '&:hover': {
                            backgroundColor: alpha(
                              theme.palette.primary.main,
                              0.15,
                            ),
                          },
                        },
                        '&:hover': {
                          backgroundColor: alpha(
                            theme.palette.action.hover,
                            0.1,
                          ),
                          color: 'text.primary',
                          '& .MuiListItemIcon-root': { color: 'primary.main' },
                        },
                      }}
                    >
                      <ListItemIcon
                        sx={{
                          minWidth: 36,
                          color: isActive ? 'primary.main' : 'text.disabled',
                          transition: 'color 0.2s',
                        }}
                      >
                        {item.icon}
                      </ListItemIcon>
                      <ListItemText
                        primary={item.text}
                        primaryTypographyProps={{
                          variant: 'body2',
                          fontWeight: isActive ? 600 : 500,
                          fontSize: '0.875rem',
                        }}
                      />
                    </ListItemButton>
                  </ListItem>
                );
              })}
            </List>
          </Box>
        ))}
      </Box>

      {/* 3. Footer */}
      <Divider sx={{ opacity: 0.5 }} />
      <Box sx={{ p: 2, textAlign: 'center' }}>
        <Typography
          variant="caption"
          color="text.disabled"
          sx={{ display: 'block', mb: 0.5 }}
        >
          FarmHUB v0.1.0 (Beta)
        </Typography>
        <Typography
          variant="caption"
          color="text.disabled"
          sx={{ fontSize: '0.6rem' }}
        >
          © 2024 JBF All rights reserved
        </Typography>
      </Box>
    </Box>
  );
}
