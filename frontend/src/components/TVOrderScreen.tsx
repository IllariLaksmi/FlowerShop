import React, { useEffect, useState } from 'react';
import {
  Box,
  Typography,
  Card,
  CardContent,
  Grid,
  Chip,
  Avatar,
  List,
  ListItem,
  ListItemText,
  ListItemAvatar,
  Divider,
} from '@mui/material';
import {
  ShoppingCart,
  Person,
  AttachMoney,
  Schedule,
} from '@mui/icons-material';
import { useAppDispatch, useAppSelector } from '../store/hooks';
import { setOrders } from '../store/slices/ordersSlice';
import { signalRService } from '../services/signalR';
import api from '../services/api';

const TVOrderScreen: React.FC = () => {
  const dispatch = useAppDispatch();
  const { orders } = useAppSelector(state => state.orders);
  const [currentTime, setCurrentTime] = useState(new Date());

  useEffect(() => {
    const timer = setInterval(() => {
      setCurrentTime(new Date());
    }, 1000);

    return () => clearInterval(timer);
  }, []);

  useEffect(() => {
    const fetchOrders = async () => {
      try {
        const response = await api.get('/orders');
        dispatch(setOrders(response.data));
      } catch (error) {
        console.error('Error fetching orders:', error);
      }
    };

    fetchOrders();
  }, [dispatch]);

  useEffect(() => {
    const initializeSignalR = async () => {
      await signalRService.startConnection();
      await signalRService.joinOrderGroup();

      signalRService.onOrderCreated((order) => {
        dispatch(setOrders([order, ...orders]));
      });

      signalRService.onOrderCancelled((order) => {
        dispatch(setOrders(orders.map(o => o.id === order.id ? order : o)));
      });
    };

    initializeSignalR();

    return () => {
      signalRService.leaveOrderGroup();
      signalRService.stopConnection();
    };
  }, [dispatch, orders]);

  const getStatusColor = (status: string) => {
    switch (status.toLowerCase()) {
      case 'pending':
        return 'warning';
      case 'confirmed':
        return 'info';
      case 'inprogress':
        return 'primary';
      case 'completed':
        return 'success';
      case 'cancelled':
        return 'error';
      default:
        return 'default';
    }
  };

  const recentOrders = orders.slice(0, 10);

  return (
    <Box sx={{ 
      minHeight: '100vh', 
      background: 'linear-gradient(135deg, #667eea 0%, #764ba2 100%)',
      p: 3 
    }}>
      <Box sx={{ 
        maxWidth: 1200, 
        mx: 'auto',
        background: 'rgba(255, 255, 255, 0.95)',
        borderRadius: 2,
        p: 3,
        boxShadow: '0 8px 32px rgba(0, 0, 0, 0.1)'
      }}>
        {/* Header */}
        <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 4 }}>
          <Box sx={{ display: 'flex', alignItems: 'center' }}>
            <ShoppingCart sx={{ fontSize: 40, color: 'primary.main', mr: 2 }} />
            <Box>
              <Typography variant="h3" component="h1" sx={{ fontWeight: 'bold', color: 'primary.main' }}>
                FlowerShop Orders
              </Typography>
              <Typography variant="h6" color="text.secondary">
                Real-time Order Dashboard
              </Typography>
            </Box>
          </Box>
          <Box sx={{ textAlign: 'right' }}>
            <Typography variant="h4" sx={{ fontWeight: 'bold' }}>
              {currentTime.toLocaleTimeString()}
            </Typography>
            <Typography variant="h6" color="text.secondary">
              {currentTime.toLocaleDateString()}
            </Typography>
          </Box>
        </Box>

        {/* Stats Cards */}
        <Grid container spacing={3} sx={{ mb: 4 }}>
          <Grid item xs={12} sm={6} md={3}>
            <Card sx={{ background: 'linear-gradient(45deg, #4CAF50, #45a049)' }}>
              <CardContent>
                <Box sx={{ display: 'flex', alignItems: 'center' }}>
                  <ShoppingCart sx={{ fontSize: 40, color: 'white', mr: 2 }} />
                  <Box>
                    <Typography variant="h4" sx={{ color: 'white', fontWeight: 'bold' }}>
                      {orders.length}
                    </Typography>
                    <Typography variant="body2" sx={{ color: 'white' }}>
                      Total Orders
                    </Typography>
                  </Box>
                </Box>
              </CardContent>
            </Card>
          </Grid>
          <Grid item xs={12} sm={6} md={3}>
            <Card sx={{ background: 'linear-gradient(45deg, #2196F3, #1976D2)' }}>
              <CardContent>
                <Box sx={{ display: 'flex', alignItems: 'center' }}>
                  <Schedule sx={{ fontSize: 40, color: 'white', mr: 2 }} />
                  <Box>
                    <Typography variant="h4" sx={{ color: 'white', fontWeight: 'bold' }}>
                      {orders.filter(o => o.status === 'Pending').length}
                    </Typography>
                    <Typography variant="body2" sx={{ color: 'white' }}>
                      Pending Orders
                    </Typography>
                  </Box>
                </Box>
              </CardContent>
            </Card>
          </Grid>
          <Grid item xs={12} sm={6} md={3}>
            <Card sx={{ background: 'linear-gradient(45deg, #FF9800, #F57C00)' }}>
              <CardContent>
                <Box sx={{ display: 'flex', alignItems: 'center' }}>
                  <Person sx={{ fontSize: 40, color: 'white', mr: 2 }} />
                  <Box>
                    <Typography variant="h4" sx={{ color: 'white', fontWeight: 'bold' }}>
                      {new Set(orders.map(o => o.customerId)).size}
                    </Typography>
                    <Typography variant="body2" sx={{ color: 'white' }}>
                      Active Customers
                    </Typography>
                  </Box>
                </Box>
              </CardContent>
            </Card>
          </Grid>
          <Grid item xs={12} sm={6} md={3}>
            <Card sx={{ background: 'linear-gradient(45deg, #9C27B0, #7B1FA2)' }}>
              <CardContent>
                <Box sx={{ display: 'flex', alignItems: 'center' }}>
                  <AttachMoney sx={{ fontSize: 40, color: 'white', mr: 2 }} />
                  <Box>
                    <Typography variant="h4" sx={{ color: 'white', fontWeight: 'bold' }}>
                      ${orders.reduce((sum, o) => sum + o.total, 0).toFixed(2)}
                    </Typography>
                    <Typography variant="body2" sx={{ color: 'white' }}>
                      Total Revenue
                    </Typography>
                  </Box>
                </Box>
              </CardContent>
            </Card>
          </Grid>
        </Grid>

        {/* Recent Orders */}
        <Typography variant="h5" sx={{ mb: 3, fontWeight: 'bold' }}>
          Recent Orders
        </Typography>
        
        <Grid container spacing={2}>
          {recentOrders.map((order) => (
            <Grid item xs={12} sm={6} md={4} key={order.id}>
              <Card sx={{ 
                height: '100%',
                transition: 'transform 0.2s',
                '&:hover': {
                  transform: 'translateY(-4px)',
                  boxShadow: '0 8px 25px rgba(0,0,0,0.15)'
                }
              }}>
                <CardContent>
                  <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', mb: 2 }}>
                    <Typography variant="h6" sx={{ fontWeight: 'bold' }}>
                      {order.orderNumber}
                    </Typography>
                    <Chip 
                      label={order.status} 
                      color={getStatusColor(order.status) as any}
                      size="small"
                    />
                  </Box>
                  
                  <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
                    <Avatar sx={{ width: 32, height: 32, mr: 2, bgcolor: 'primary.main' }}>
                      <Person />
                    </Avatar>
                    <Box>
                      <Typography variant="body2" color="text.secondary">
                        Customer #{order.customerId}
                      </Typography>
                      <Typography variant="body2" color="text.secondary">
                        {order.customerName || 'Unknown Customer'}
                      </Typography>
                    </Box>
                  </Box>
                  
                  <Divider sx={{ my: 1 }} />
                  
                  <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                    <Typography variant="h6" sx={{ fontWeight: 'bold', color: 'primary.main' }}>
                      ${order.total.toFixed(2)}
                    </Typography>
                    <Typography variant="body2" color="text.secondary">
                      {new Date(order.createdAt).toLocaleString()}
                    </Typography>
                  </Box>
                </CardContent>
              </Card>
            </Grid>
          ))}
        </Grid>

        {recentOrders.length === 0 && (
          <Box sx={{ textAlign: 'center', py: 8 }}>
            <ShoppingCart sx={{ fontSize: 80, color: 'text.secondary', mb: 2 }} />
            <Typography variant="h6" color="text.secondary">
              No orders yet
            </Typography>
            <Typography variant="body2" color="text.secondary">
              Orders will appear here in real-time
            </Typography>
          </Box>
        )}
      </Box>
    </Box>
  );
};

export default TVOrderScreen;
