import * as signalR from '@microsoft/signalr';

class SignalRService {
  private connection: signalR.HubConnection | null = null;

  async startConnection(): Promise<void> {
    if (this.connection?.state === signalR.HubConnectionState.Connected) {
      return;
    }

    this.connection = new signalR.HubConnectionBuilder()
      .withUrl('/orderHub', {
        accessTokenFactory: () => {
          return localStorage.getItem('token') || '';
        }
      })
      .withAutomaticReconnect()
      .build();

    try {
      await this.connection.start();
      console.log('SignalR connection established');
    } catch (error) {
      console.error('Error starting SignalR connection:', error);
    }
  }

  async stopConnection(): Promise<void> {
    if (this.connection) {
      await this.connection.stop();
      this.connection = null;
    }
  }

  onOrderCreated(callback: (order: any) => void): void {
    if (this.connection) {
      this.connection.on('OrderCreated', callback);
    }
  }

  onOrderCancelled(callback: (order: any) => void): void {
    if (this.connection) {
      this.connection.on('OrderCancelled', callback);
    }
  }

  onPaymentRegistered(callback: (payment: any) => void): void {
    if (this.connection) {
      this.connection.on('PaymentRegistered', callback);
    }
  }

  async joinOrderGroup(): Promise<void> {
    if (this.connection) {
      await this.connection.invoke('JoinOrderGroup', 'orders');
    }
  }

  async leaveOrderGroup(): Promise<void> {
    if (this.connection) {
      await this.connection.invoke('LeaveOrderGroup', 'orders');
    }
  }
}

export const signalRService = new SignalRService();
