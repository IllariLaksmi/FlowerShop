import React, { useEffect } from 'react';
import {
  Box,
  Typography,
  Card,
  CardContent,
  Grid,
  Chip,
  Button,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  TextField,
  FormControl,
  InputLabel,
  Select,
  MenuItem,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Paper,
  IconButton,
  Alert,
  Snackbar,
} from '@mui/material';
import {
  Add,
  Edit,
  Cancel,
  Payment,
  ShoppingCart,
  Person,
  AttachMoney,
} from '@mui/icons-material';
import { useAppDispatch, useAppSelector } from '../store/hooks';
import { setOrders, addOrder, updateOrder } from '../store/slices/ordersSlice';
import { setCustomers } from '../store/slices/customersSlice';
import { setProducts } from '../store/slices/productsSlice';
import api from '../services/api';

const Orders: React.FC = () => {
  const dispatch = useAppDispatch();
  const { orders } = useAppSelector(state => state.orders);
  const { customers } = useAppSelector(state => state.customers);
  const { products } = useAppSelector(state => state.products);
  
  const [openOrderDialog, setOpenOrderDialog] = useState(false);
  const [openPaymentDialog, setOpenPaymentDialog] = useState(false);
  const [selectedOrder, setSelectedOrder] = useState<any>(null);
  const [orderFormData, setOrderFormData] = useState({
    customerId: '',
    notes: '',
    deliveryAddress: '',
    deliveryDate: '',
    deliveryTime: '',
    items: [{ productId: '', quantity: 1, unitPrice: 0, notes: '' }],
  });
  const [paymentFormData, setPaymentFormData] = useState({
    amount: 0,
    method: 'Cash',
    transactionId: '',
    notes: '',
  });
  const [snackbar, setSnackbar] = useState({ open: false, message: '', severity: 'success' as 'success' | 'error' });

  useEffect(() => {
    fetchData();
  }, []);

  const fetchData = async () => {
    try {
      const [ordersRes, customersRes, productsRes] = await Promise.all([
        api.get('/orders'),
        api.get('/customers'),
        api.get('/products')
      ]);

      dispatch(setOrders(ordersRes.data));
      dispatch(setCustomers(customersRes.data));
      dispatch(setProducts(productsRes.data));
    } catch (error) {
      console.error('Error fetching data:', error);
    }
  };

  const handleOpenOrderDialog = (order?: any) => {
    if (order) {
      setSelectedOrder(order);
      setOrderFormData({
        customerId: order.customerId.toString(),
        notes: order.notes || '',
        deliveryAddress: order.deliveryAddress || '',
        deliveryDate: order.deliveryDate || '',
        deliveryTime: order.deliveryTime || '',
        items: order.items || [{ productId: '', quantity: 1, unitPrice: 0, notes: '' }],
      });
    } else {
      setSelectedOrder(null);
      setOrderFormData({
        customerId: '',
        notes: '',
        deliveryAddress: '',
        deliveryDate: '',
        deliveryTime: '',
        items: [{ productId: '', quantity: 1, unitPrice: 0, notes: '' }],
      });
    }
    setOpenOrderDialog(true);
  };

  const handleCloseOrderDialog = () => {
    setOpenOrderDialog(false);
    setSelectedOrder(null);
  };

  const handleOpenPaymentDialog = (order: any) => {
    setSelectedOrder(order);
    setPaymentFormData({
      amount: order.total,
      method: 'Cash',
      transactionId: '',
      notes: '',
    });
    setOpenPaymentDialog(true);
  };

  const handleClosePaymentDialog = () => {
    setOpenPaymentDialog(false);
    setSelectedOrder(null);
  };

  const handleSubmitOrder = async () => {
    try {
      const orderData = {
        ...orderFormData,
        customerId: parseInt(orderFormData.customerId),
        items: orderFormData.items.map(item => ({
          ...item,
          productId: parseInt(item.productId),
          quantity: parseInt(item.quantity.toString()),
          unitPrice: parseFloat(item.unitPrice.toString()),
        })),
      };

      if (selectedOrder) {
        // Update existing order
        const response = await api.put(`/orders/${selectedOrder.id}`, orderData);
        dispatch(updateOrder(response.data));
        setSnackbar({ open: true, message: 'Order updated successfully', severity: 'success' });
      } else {
        // Create new order
        const response = await api.post('/orders', orderData);
        dispatch(addOrder(response.data));
        setSnackbar({ open: true, message: 'Order created successfully', severity: 'success' });
      }
      handleCloseOrderDialog();
    } catch (error) {
      setSnackbar({ open: true, message: 'Error saving order', severity: 'error' });
    }
  };

  const handleSubmitPayment = async () => {
    try {
      await api.post(`/orders/${selectedOrder.id}/payments`, paymentFormData);
      setSnackbar({ open: true, message: 'Payment registered successfully', severity: 'success' });
      handleClosePaymentDialog();
      fetchData(); // Refresh orders
    } catch (error) {
      setSnackbar({ open: true, message: 'Error registering payment', severity: 'error' });
    }
  };

  const handleCancelOrder = async (order: any) => {
    try {
      await api.post(`/orders/${order.id}/cancel`, { reason: 'Cancelled by user' });
      setSnackbar({ open: true, message: 'Order cancelled successfully', severity: 'success' });
      fetchData(); // Refresh orders
    } catch (error) {
      setSnackbar({ open: true, message: 'Error cancelling order', severity: 'error' });
    }
  };

  const getStatusChip = (status: string) => {
    const statusConfig = {
      Pending: { color: 'warning' as const, label: 'Pending' },
      Confirmed: { color: 'info' as const, label: 'Confirmed' },
      InProgress: { color: 'primary' as const, label: 'In Progress' },
      Completed: { color: 'success' as const, label: 'Completed' },
      Cancelled: { color: 'error' as const, label: 'Cancelled' },
    };

    const config = statusConfig[status as keyof typeof statusConfig] || { color: 'default' as const, label: status };
    return <Chip label={config.label} color={config.color} size="small" />;
  };

  const getCustomerName = (customerId: number) => {
    const customer = customers.find(c => c.id === customerId);
    return customer ? customer.fullName : `Customer #${customerId}`;
  };

  const totalRevenue = orders.reduce((sum, order) => sum + order.total, 0);
  const pendingOrders = orders.filter(order => order.status === 'Pending').length;
  const completedOrders = orders.filter(order => order.status === 'Completed').length;

  return (
    <Box>
      <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3 }}>
        <Typography variant="h4" component="h1">
          Order Management
        </Typography>
        <Button
          variant="contained"
          startIcon={<Add />}
          onClick={() => handleOpenOrderDialog()}
        >
          Create Order
        </Button>
      </Box>

      {/* Stats Cards */}
      <Grid container spacing={3} sx={{ mb: 4 }}>
        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box sx={{ display: 'flex', alignItems: 'center' }}>
                <ShoppingCart sx={{ fontSize: 40, color: 'primary.main', mr: 2 }} />
                <Box>
                  <Typography variant="h4" component="div">
                    {orders.length}
                  </Typography>
                  <Typography color="text.secondary">
                    Total Orders
                  </Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>

        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box sx={{ display: 'flex', alignItems: 'center' }}>
                <AttachMoney sx={{ fontSize: 40, color: 'success.main', mr: 2 }} />
                <Box>
                  <Typography variant="h4" component="div">
                    ${totalRevenue.toFixed(2)}
                  </Typography>
                  <Typography color="text.secondary">
                    Total Revenue
                  </Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>

        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box sx={{ display: 'flex', alignItems: 'center' }}>
                <Person sx={{ fontSize: 40, color: 'warning.main', mr: 2 }} />
                <Box>
                  <Typography variant="h4" component="div">
                    {pendingOrders}
                  </Typography>
                  <Typography color="text.secondary">
                    Pending Orders
                  </Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>

        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box sx={{ display: 'flex', alignItems: 'center' }}>
                <Cancel sx={{ fontSize: 40, color: 'info.main', mr: 2 }} />
                <Box>
                  <Typography variant="h4" component="div">
                    {completedOrders}
                  </Typography>
                  <Typography color="text.secondary">
                    Completed Orders
                  </Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
      </Grid>

      {/* Orders Table */}
      <TableContainer component={Paper}>
        <Table>
          <TableHead>
            <TableRow>
              <TableCell>Order Number</TableCell>
              <TableCell>Customer</TableCell>
              <TableCell>Status</TableCell>
              <TableCell>Total</TableCell>
              <TableCell>Created</TableCell>
              <TableCell>Actions</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {orders.map((order) => (
              <TableRow key={order.id}>
                <TableCell>
                  <Typography variant="subtitle2">{order.orderNumber}</Typography>
                </TableCell>
                <TableCell>{getCustomerName(order.customerId)}</TableCell>
                <TableCell>{getStatusChip(order.status)}</TableCell>
                <TableCell>${order.total.toFixed(2)}</TableCell>
                <TableCell>{new Date(order.createdAt).toLocaleDateString()}</TableCell>
                <TableCell>
                  <Box sx={{ display: 'flex', gap: 1 }}>
                    <IconButton onClick={() => handleOpenOrderDialog(order)}>
                      <Edit />
                    </IconButton>
                    <IconButton onClick={() => handleOpenPaymentDialog(order)}>
                      <Payment />
                    </IconButton>
                    {order.status === 'Pending' && (
                      <IconButton onClick={() => handleCancelOrder(order)}>
                        <Cancel />
                      </IconButton>
                    )}
                  </Box>
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </TableContainer>

      {/* Create/Edit Order Dialog */}
      <Dialog open={openOrderDialog} onClose={handleCloseOrderDialog} maxWidth="md" fullWidth>
        <DialogTitle>
          {selectedOrder ? 'Edit Order' : 'Create New Order'}
        </DialogTitle>
        <DialogContent>
          <Grid container spacing={2} sx={{ mt: 1 }}>
            <Grid item xs={12} sm={6}>
              <FormControl fullWidth>
                <InputLabel>Customer</InputLabel>
                <Select
                  value={orderFormData.customerId}
                  onChange={(e) => setOrderFormData({ ...orderFormData, customerId: e.target.value })}
                  label="Customer"
                >
                  {customers.map((customer) => (
                    <MenuItem key={customer.id} value={customer.id}>
                      {customer.fullName}
                    </MenuItem>
                  ))}
                </Select>
              </FormControl>
            </Grid>
            <Grid item xs={12} sm={6}>
              <TextField
                fullWidth
                label="Delivery Address"
                value={orderFormData.deliveryAddress}
                onChange={(e) => setOrderFormData({ ...orderFormData, deliveryAddress: e.target.value })}
              />
            </Grid>
            <Grid item xs={12} sm={6}>
              <TextField
                fullWidth
                label="Delivery Date"
                type="date"
                value={orderFormData.deliveryDate}
                onChange={(e) => setOrderFormData({ ...orderFormData, deliveryDate: e.target.value })}
                InputLabelProps={{ shrink: true }}
              />
            </Grid>
            <Grid item xs={12} sm={6}>
              <TextField
                fullWidth
                label="Delivery Time"
                type="time"
                value={orderFormData.deliveryTime}
                onChange={(e) => setOrderFormData({ ...orderFormData, deliveryTime: e.target.value })}
                InputLabelProps={{ shrink: true }}
              />
            </Grid>
            <Grid item xs={12}>
              <TextField
                fullWidth
                label="Notes"
                value={orderFormData.notes}
                onChange={(e) => setOrderFormData({ ...orderFormData, notes: e.target.value })}
                multiline
                rows={3}
              />
            </Grid>
          </Grid>
        </DialogContent>
        <DialogActions>
          <Button onClick={handleCloseOrderDialog}>Cancel</Button>
          <Button onClick={handleSubmitOrder} variant="contained">
            {selectedOrder ? 'Update' : 'Create'}
          </Button>
        </DialogActions>
      </Dialog>

      {/* Payment Dialog */}
      <Dialog open={openPaymentDialog} onClose={handleClosePaymentDialog} maxWidth="sm" fullWidth>
        <DialogTitle>Register Payment</DialogTitle>
        <DialogContent>
          <Grid container spacing={2} sx={{ mt: 1 }}>
            <Grid item xs={12} sm={6}>
              <TextField
                fullWidth
                label="Amount"
                type="number"
                value={paymentFormData.amount}
                onChange={(e) => setPaymentFormData({ ...paymentFormData, amount: parseFloat(e.target.value) })}
                required
              />
            </Grid>
            <Grid item xs={12} sm={6}>
              <FormControl fullWidth>
                <InputLabel>Payment Method</InputLabel>
                <Select
                  value={paymentFormData.method}
                  onChange={(e) => setPaymentFormData({ ...paymentFormData, method: e.target.value })}
                  label="Payment Method"
                >
                  <MenuItem value="Cash">Cash</MenuItem>
                  <MenuItem value="CreditCard">Credit Card</MenuItem>
                  <MenuItem value="DebitCard">Debit Card</MenuItem>
                  <MenuItem value="BankTransfer">Bank Transfer</MenuItem>
                  <MenuItem value="DigitalWallet">Digital Wallet</MenuItem>
                </Select>
              </FormControl>
            </Grid>
            <Grid item xs={12} sm={6}>
              <TextField
                fullWidth
                label="Transaction ID"
                value={paymentFormData.transactionId}
                onChange={(e) => setPaymentFormData({ ...paymentFormData, transactionId: e.target.value })}
              />
            </Grid>
            <Grid item xs={12} sm={6}>
              <TextField
                fullWidth
                label="Notes"
                value={paymentFormData.notes}
                onChange={(e) => setPaymentFormData({ ...paymentFormData, notes: e.target.value })}
              />
            </Grid>
          </Grid>
        </DialogContent>
        <DialogActions>
          <Button onClick={handleClosePaymentDialog}>Cancel</Button>
          <Button onClick={handleSubmitPayment} variant="contained">
            Register Payment
          </Button>
        </DialogActions>
      </Dialog>

      <Snackbar
        open={snackbar.open}
        autoHideDuration={6000}
        onClose={() => setSnackbar({ ...snackbar, open: false })}
      >
        <Alert
          onClose={() => setSnackbar({ ...snackbar, open: false })}
          severity={snackbar.severity}
        >
          {snackbar.message}
        </Alert>
      </Snackbar>
    </Box>
  );
};

export default Orders;
