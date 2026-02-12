'use client';

import {
  Box,
  Container,
  Paper,
  TextField,
  Button,
  Typography,
  InputAdornment,
  IconButton,
  Link,
  useTheme,
  CircularProgress,
} from '@mui/material';
import { alpha } from '@mui/material/styles';
import Image from 'next/image';
import {
  Visibility,
  VisibilityOff,
  Lock as LockIcon,
  AccountCircle,
} from '@mui/icons-material';
import logoJbfRed from '@/assets/svg/logo_jbf_red.svg';
import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import * as z from 'zod';
import Swal from 'sweetalert2';
import { useRouter } from 'next/navigation';
import { authService } from '../services/auth.service';

const loginSchema = z.object({
  username: z.string().min(1, 'กรุณากรอกชื่อผู้ใช้งาน'),
  password: z
    .string()
    .min(1, 'กรุณากรอกรหัสผ่าน')
    .min(6, 'รหัสผ่านต้องมีอย่างน้อย 6 ตัวอักษร'),
});

type LoginFormInputs = z.infer<typeof loginSchema>;

export default function LoginPage() {
  const theme = useTheme();
  const router = useRouter();
  const [showPassword, setShowPassword] = useState(false);

  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<LoginFormInputs>({
    resolver: zodResolver(loginSchema),
    defaultValues: {
      username: '',
      password: '',
    },
  });

  const togglePasswordVisibility = () => {
    setShowPassword((prev) => !prev);
  };

  const onSubmit = async (data: LoginFormInputs) => {
    try {
      const response = await authService.login({
        username: data.username,
        password: data.password,
      });

      if (response?.token) {
        Swal.fire({
          title: 'เข้าสู่ระบบสำเร็จ!',
          text: 'กำลังนำท่านเข้าสู่ระบบ...',
          icon: 'success',
          timer: 1500,
          showConfirmButton: false,
          timerProgressBar: true,
        }).then(() => {
          router.push('/operations/dashboard');
        });
      } else {
        Swal.fire({
          title: 'เข้าสู่ระบบไม่สำเร็จ',
          text: 'ชื่อผู้ใช้งานหรือรหัสผ่านไม่ถูกต้อง',
          icon: 'error',
          confirmButtonText: 'ตกลง',
          confirmButtonColor: '#d33',
        });
      }
    } catch (error) {
      console.error('Login Error:', error);
      Swal.fire({
        title: 'เกิดข้อผิดพลาด',
        text: 'ไม่สามารถเชื่อมต่อระบบได้ กรุณาลองใหม่อีกครั้ง',
        icon: 'error',
      });
    }
  };

  const bgGradient =
    theme.palette.mode === 'dark'
      ? `linear-gradient(135deg, ${alpha(theme.palette.background.default, 0.9)} 0%, ${alpha(
          theme.palette.primary.dark,
          0.4
        )} 100%)`
      : `linear-gradient(135deg, ${theme.palette.success.light} 0%, ${theme.palette.primary.light} 100%)`;

  return (
    <Box
      sx={{
        minHeight: '100vh',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        background: bgGradient,
        padding: 3,
        position: 'relative',
        transition: 'background 0.3s',
      }}
    >
      <Box
        sx={{
          position: 'absolute',
          top: 50,
          left: 180,
          width: 80,
          height: 80,
          borderRadius: '50%',
          backgroundColor: theme.palette.primary.main,
          opacity: theme.palette.mode === 'dark' ? 0.2 : 0.1,
          filter: 'blur(40px)',
        }}
      />
      <Box
        sx={{
          position: 'absolute',
          bottom: 50,
          right: 150,
          width: 120,
          height: 120,
          borderRadius: '50%',
          backgroundColor: theme.palette.secondary.main,
          opacity: theme.palette.mode === 'dark' ? 0.15 : 0.08,
          filter: 'blur(60px)',
        }}
      />

      <Container maxWidth="lg">
        <Paper
          elevation={theme.palette.mode === 'dark' ? 4 : 24}
          sx={{
            display: 'flex',
            borderRadius: 4,
            overflow: 'hidden',
            maxWidth: 900,
            margin: '0 auto',
            bgcolor: 'background.paper',
            border: theme.palette.mode === 'dark' ? '1px solid' : 'none',
            borderColor: 'divider',
          }}
        >
          <Box
            sx={{
              width: '50%',
              position: 'relative',
              backgroundColor:
                theme.palette.mode === 'dark'
                  ? alpha(theme.palette.primary.main, 0.05)
                  : alpha(theme.palette.grey[50], 0.5),
              display: { xs: 'none', md: 'flex' },
              flexDirection: 'column',
              alignItems: 'center',
              justifyContent: 'center',
              padding: 4,
              borderRight: 1,
              borderColor: 'divider',
            }}
          >
            <Box
              sx={{
                width: '100%',
                maxWidth: 300,
                height: 300,
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                flexDirection: 'column',
                gap: 2,
              }}
            >
              <Box
                sx={{
                  width: 150,
                  height: 150,
                  borderRadius: 3,
                  backgroundColor:
                    theme.palette.mode === 'dark'
                      ? alpha(theme.palette.common.white, 0.05)
                      : 'common.white',
                  boxShadow: theme.shadows[1],
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                }}
              >
                <Image
                  src={logoJbfRed}
                  alt="Logo"
                  width={150}
                  height={150}
                  style={{
                    filter:
                      theme.palette.mode === 'dark'
                        ? 'drop-shadow(0 0 10px rgba(255,255,255,0.2))'
                        : 'none',
                  }}
                />
              </Box>

              <Box sx={{ textAlign: 'center', mt: 2 }}>
                <Typography
                  variant="h5"
                  sx={{
                    color: 'text.primary',
                    fontWeight: 700,
                    mb: 1,
                  }}
                >
                  ระบบจัดการฟาร์มหมู
                </Typography>
                <Typography
                  variant="body2"
                  sx={{
                    color: 'text.secondary',
                    maxWidth: 300,
                    lineHeight: 1.6,
                  }}
                >
                  ระบบบริหารจัดการฟาร์มเลี้ยงสุกรอัจฉริยะ
                  เพื่อการจัดการที่มีประสิทธิภาพ
                </Typography>
              </Box>
            </Box>
          </Box>

          <Box
            sx={{
              width: { xs: '100%', md: '50%' },
              padding: { xs: 4, sm: 5 },
              backgroundColor: 'background.paper',
              position: 'relative',
            }}
          >
            <Box sx={{ mb: 4, mt: 2 }}>
              <Typography
                variant="h4"
                component="h1"
                gutterBottom
                sx={{
                  fontWeight: 700,
                  color: 'primary.main',
                }}
              >
                เข้าสู่ระบบ
              </Typography>
              <Typography variant="body2" color="text.secondary">
                กรุณากรอกข้อมูลเพื่อเข้าใช้งานระบบ
              </Typography>
            </Box>

            <Box component="form" onSubmit={handleSubmit(onSubmit)} noValidate>
              <Box sx={{ mb: 2.5 }}>
                <Typography
                  variant="caption"
                  sx={{
                    display: 'block',
                    mb: 0.5,
                    color: 'text.primary',
                    fontWeight: 600,
                  }}
                >
                  ชื่อผู้ใช้งาน
                </Typography>
                <TextField
                  fullWidth
                  type="text"
                  {...register('username')}
                  error={!!errors.username}
                  helperText={errors.username?.message || ' '}
                  disabled={isSubmitting}
                  placeholder="กรอกชื่อผู้ใช้งาน"
                  variant="outlined"
                  autoComplete="username"
                  InputProps={{
                    startAdornment: (
                      <InputAdornment position="start">
                        <AccountCircle color="primary" />
                      </InputAdornment>
                    ),
                  }}
                  sx={{
                    '& .MuiOutlinedInput-root': {
                      borderRadius: 2,
                      backgroundColor:
                        theme.palette.mode === 'dark'
                          ? alpha(theme.palette.common.white, 0.03)
                          : 'transparent',
                      '& fieldset': {
                        borderColor:
                          theme.palette.mode === 'dark'
                            ? 'rgba(255, 255, 255, 0.15)'
                            : 'grey.300',
                      },
                      '&:hover fieldset': {
                        borderColor: 'primary.main',
                      },
                      '&.Mui-focused fieldset': {
                        borderColor: 'primary.main',
                      },
                      '& input': {
                        color: 'text.primary',
                      },
                    },
                  }}
                />
              </Box>

              <Box sx={{ mb: 1 }}>
                <Typography
                  variant="caption"
                  sx={{
                    display: 'block',
                    mb: 0.5,
                    color: 'text.primary',
                    fontWeight: 600,
                  }}
                >
                  รหัสผ่าน
                </Typography>
                <TextField
                  fullWidth
                  type={showPassword ? 'text' : 'password'}
                  {...register('password')}
                  error={!!errors.password}
                  helperText={errors.password?.message || ' '}
                  disabled={isSubmitting}
                  placeholder="••••••••••••"
                  variant="outlined"
                  autoComplete="current-password"
                  InputProps={{
                    startAdornment: (
                      <InputAdornment position="start">
                        <LockIcon color="primary" />
                      </InputAdornment>
                    ),
                    endAdornment: (
                      <InputAdornment position="end">
                        <IconButton
                          aria-label="toggle password visibility"
                          onClick={togglePasswordVisibility}
                          edge="end"
                          size="small"
                          sx={{ color: 'text.secondary' }}
                        >
                          {showPassword ? <VisibilityOff /> : <Visibility />}
                        </IconButton>
                      </InputAdornment>
                    ),
                  }}
                  sx={{
                    '& .MuiOutlinedInput-root': {
                      borderRadius: 2,
                      backgroundColor:
                        theme.palette.mode === 'dark'
                          ? alpha(theme.palette.common.white, 0.03)
                          : 'transparent',
                      '& fieldset': {
                        borderColor:
                          theme.palette.mode === 'dark'
                            ? 'rgba(255, 255, 255, 0.15)'
                            : 'grey.300',
                      },
                      '&:hover fieldset': {
                        borderColor: 'primary.main',
                      },
                      '&.Mui-focused fieldset': {
                        borderColor: 'primary.main',
                      },
                      '& input': {
                        color: 'text.primary',
                      },
                    },
                  }}
                />
              </Box>

              <Box sx={{ textAlign: 'right', mb: 3 }}>
                <Link
                  href="#"
                  underline="hover"
                  sx={{
                    color: 'text.secondary',
                    fontSize: '0.8rem',
                    cursor: 'pointer',
                  }}
                >
                  ลืมรหัสผ่าน?
                </Link>
              </Box>

              <Button
                fullWidth
                type="submit"
                variant="contained"
                size="large"
                disabled={isSubmitting}
                sx={{
                  mb: 3,
                  py: 1.5,
                  borderRadius: 2,
                  textTransform: 'none',
                  fontSize: '1rem',
                  fontWeight: 700,
                  height: 50,
                  boxShadow: theme.shadows[4],
                }}
              >
                {isSubmitting ? (
                  <CircularProgress size={24} color="inherit" />
                ) : (
                  'เข้าสู่ระบบ'
                )}
              </Button>

              <Box sx={{ textAlign: 'center' }}>
                <Typography
                  variant="body2"
                  color="text.secondary"
                  sx={{ fontSize: '0.875rem' }}
                >
                  ต้องการความช่วยเหลือ?{' '}
                  <Link
                    href="#"
                    underline="hover"
                    sx={{
                      color: 'primary.main',
                      fontWeight: 600,
                      cursor: 'pointer',
                    }}
                  >
                    ติดต่อผู้ดูแลระบบ
                  </Link>
                </Typography>
              </Box>
            </Box>

            <Box
              sx={{
                position: 'absolute',
                bottom: 20,
                right: 20,
                opacity: 0.05,
                pointerEvents: 'none',
                filter:
                  theme.palette.mode === 'dark'
                    ? 'grayscale(100%) opacity(0.5)'
                    : 'none',
              }}
            >
              <svg width="150" height="150" viewBox="0 0 150 150">
                <rect
                  x="30"
                  y="70"
                  width="90"
                  height="60"
                  fill={theme.palette.primary.main}
                />
                <polygon
                  points="75,40 30,70 120,70"
                  fill={theme.palette.primary.main}
                />
                <rect
                  x="60"
                  y="90"
                  width="30"
                  height="40"
                  fill={theme.palette.primary.dark}
                />
                <circle
                  cx="100"
                  cy="95"
                  r="8"
                  fill={theme.palette.primary.dark}
                />
              </svg>
            </Box>
          </Box>
        </Paper>
      </Container>
    </Box>
  );
}
