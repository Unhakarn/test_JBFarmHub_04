'use client';

import {
  AppBar,
  Toolbar,
  Typography,
  IconButton,
  Avatar,
  Box,
  Menu,
  MenuItem,
  Stack,
  Tooltip,
  InputBase,
  Divider,
  ListItemIcon,
} from '@mui/material';
import {
  Menu as MenuIcon,
  NotificationsOutlined,
  HelpOutline,
  Refresh,
  Search,
  Logout,
  AccountCircle,
} from '@mui/icons-material';
import { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { useTheme, alpha } from '@mui/material/styles';
import { authService, User } from '@/features/auth/services/auth.service';
import Swal from 'sweetalert2';
import ThemeToggle from '../UIElements/ThemeToggle';

interface TopMainBarProps {
  onSidebarOpen: () => void;
  drawerWidth: number;
}

export default function TopMainBar({
  onSidebarOpen,
  drawerWidth,
}: TopMainBarProps) {
  const router = useRouter();
  const theme = useTheme();

  // State สำหรับเก็บข้อมูล User
  const [user, setUser] = useState<User | null>(null);
  const [anchorEl, setAnchorEl] = useState<null | HTMLElement>(null);
  const [mounted, setMounted] = useState(false);

  // ดึงข้อมูล User เมื่อ Component โหลด
  useEffect(() => {
    setMounted(true);
    const currentUser = authService.getUser();
    setUser(currentUser);
  }, []);

  const handleMenu = (event: React.MouseEvent<HTMLElement>) => {
    setAnchorEl(event.currentTarget);
  };

  const handleClose = () => {
    setAnchorEl(null);
  };

  const handleLogout = () => {
    handleClose();
    Swal.fire({
      title: 'ออกจากระบบ?',
      text: 'คุณต้องการออกจากระบบใช่หรือไม่',
      icon: 'question',
      showCancelButton: true,
      confirmButtonText: 'ใช่, ออกจากระบบ',
      cancelButtonText: 'ยกเลิก',
      confirmButtonColor: theme.palette.error.main,
      cancelButtonColor: theme.palette.text.secondary,
      background: theme.palette.background.paper,
      color: theme.palette.text.primary,
      target: '#main-content',
    }).then((result) => {
      if (result.isConfirmed) {
        authService.logout(); // เรียกใช้ service
        router.push('/auth/login');
      }
    });
  };

  // Helper สำหรับดึงตัวอักษรแรกของชื่อ
  const getAvatarLetter = () => {
    return user?.firstName ? user.firstName.charAt(0).toUpperCase() : 'U';
  };

  if (!mounted) return null;

  return (
    <AppBar
      position="fixed"
      sx={{
        width: { sm: `calc(100% - ${drawerWidth}px)` },
        ml: { sm: `${drawerWidth}px` },
        backgroundColor: 'background.paper',
        color: 'text.primary',
        borderBottom: '1px solid',
        borderColor: 'divider',
        transition: theme.transitions.create(['width', 'margin'], {
          easing: theme.transitions.easing.sharp,
          duration: theme.transitions.duration.leavingScreen,
        }),
      }}
      elevation={0}
    >
      <Toolbar sx={{ px: { xs: 2, sm: 3 } }}>
        <IconButton
          color="inherit"
          aria-label="open drawer"
          edge="start"
          onClick={onSidebarOpen}
          sx={{ mr: 2, display: { sm: 'none' } }}
        >
          <MenuIcon />
        </IconButton>

        {/* Search Bar */}
        <Box
          sx={{
            flexGrow: 1,
            display: 'flex',
            alignItems: 'center',
            maxWidth: 400,
            ml: { xs: 0, sm: 2 },
          }}
        >
          <Box
            sx={{
              display: 'flex',
              alignItems: 'center',
              bgcolor: alpha(theme.palette.text.primary, 0.05),
              borderRadius: 2,
              px: 1.5,
              py: 0.5,
              width: '100%',
              transition: 'all 0.2s',
              '&:hover': {
                bgcolor: alpha(theme.palette.text.primary, 0.08),
              },
              border: '1px solid transparent',
              '&:focus-within': {
                border: '1px solid',
                borderColor: 'primary.main',
                bgcolor: 'background.paper',
                boxShadow: `0 0 0 4px ${alpha(theme.palette.primary.main, 0.1)}`,
              },
            }}
          >
            <Search sx={{ color: 'text.secondary', fontSize: 20, mr: 1 }} />
            <InputBase
              placeholder="ค้นหาข้อมูล..."
              sx={{
                fontSize: '0.9rem',
                width: '100%',
                color: 'text.primary',
                '& .MuiInputBase-input': { p: 0.5 },
              }}
            />
          </Box>
        </Box>

        <Box sx={{ flexGrow: 1 }} />

        <Stack direction="row" spacing={0.5} alignItems="center">
          <Box sx={{ color: 'text.secondary' }}>
            <ThemeToggle />
          </Box>
          <Tooltip title="รีเฟรช">
            <IconButton
              color="inherit"
              size="small"
              sx={{ color: 'text.secondary' }}
            >
              <Refresh fontSize="small" />
            </IconButton>
          </Tooltip>

          <Tooltip title="ความช่วยเหลือ">
            <IconButton
              color="inherit"
              size="small"
              sx={{ color: 'text.secondary' }}
            >
              <HelpOutline fontSize="small" />
            </IconButton>
          </Tooltip>

          <Tooltip title="การแจ้งเตือน">
            <IconButton
              color="inherit"
              size="small"
              sx={{ color: 'text.secondary', mr: 1.5 }}
            >
              <NotificationsOutlined fontSize="small" />
            </IconButton>
          </Tooltip>

          <Box>
            <Tooltip title="ตั้งค่าบัญชี">
              <Box
                onClick={handleMenu}
                sx={{
                  display: 'flex',
                  alignItems: 'center',
                  gap: 1.5,
                  cursor: 'pointer',
                  py: 0.5,
                  px: 1,
                  borderRadius: 2,
                  transition: 'all 0.2s',
                  '&:hover': {
                    bgcolor: alpha(theme.palette.text.primary, 0.05),
                  },
                }}
              >
                <Avatar
                  sx={{
                    width: 34,
                    height: 34,
                    bgcolor: alpha(theme.palette.primary.main, 0.1),
                    color: 'primary.main',
                    fontSize: '0.9rem',
                    fontWeight: 700,
                    border: '2px solid',
                    borderColor: 'background.paper',
                  }}
                >
                  {/* ถ้าไม่มีรูป แสดงตัวอักษรแรก */}
                  {getAvatarLetter()}
                </Avatar>
                <Box sx={{ display: { xs: 'none', md: 'block' } }}>
                  <Typography
                    variant="body2"
                    fontWeight="700"
                    color="text.primary"
                  >
                    {user
                      ? `${user.firstName} ${user.lastName}`
                      : 'กำลังโหลด...'}
                  </Typography>
                  <Typography
                    variant="caption"
                    color="text.secondary"
                    sx={{
                      display: 'block',
                      mt: -0.5,
                      textTransform: 'capitalize',
                    }}
                  >
                    {user?.roles?.[0] || 'User'}
                  </Typography>
                </Box>
              </Box>
            </Tooltip>
          </Box>
        </Stack>

        <Menu
          id="menu-appbar"
          anchorEl={anchorEl}
          anchorOrigin={{
            vertical: 'bottom',
            horizontal: 'right',
          }}
          keepMounted
          transformOrigin={{
            vertical: 'top',
            horizontal: 'right',
          }}
          open={Boolean(anchorEl)}
          onClose={handleClose}
          PaperProps={{
            elevation: 0,
            sx: {
              overflow: 'visible',
              filter: 'drop-shadow(0px 2px 8px rgba(0,0,0,0.1))',
              mt: 1.5,
              bgcolor: 'background.paper',
              backgroundImage: 'none',
              border: '1px solid',
              borderColor: 'divider',
              minWidth: 200,
              '&:before': {
                content: '""',
                display: 'block',
                position: 'absolute',
                top: 0,
                right: 14,
                width: 10,
                height: 10,
                bgcolor: 'background.paper',
                transform: 'translateY(-50%) rotate(45deg)',
                zIndex: 0,
                borderTop: '1px solid',
                borderLeft: '1px solid',
                borderColor: 'divider',
              },
            },
          }}
        >
          <Box px={2.5} py={1.5}>
            <Typography
              variant="subtitle2"
              fontWeight="700"
              color="text.primary"
            >
              {user ? `${user.firstName} ${user.lastName}` : 'Guest User'}
            </Typography>
            <Typography variant="caption" color="text.secondary">
              {user?.username || 'guest@example.com'}
            </Typography>
          </Box>
          <Divider />
          <MenuItem onClick={handleClose} sx={{ mt: 1 }}>
            <ListItemIcon>
              <AccountCircle fontSize="small" />
            </ListItemIcon>
            โปรไฟล์
          </MenuItem>
          <MenuItem onClick={handleLogout} sx={{ color: 'error.main', mb: 1 }}>
            <ListItemIcon>
              <Logout fontSize="small" color="error" />
            </ListItemIcon>
            ออกจากระบบ
          </MenuItem>
        </Menu>
      </Toolbar>
    </AppBar>
  );
}
