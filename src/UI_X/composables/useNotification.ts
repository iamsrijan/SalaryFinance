import { ref } from 'vue';

export interface Notification {
  id: number;
  type: 'success' | 'error' | 'info' | 'warning';
  message: string;
}

let nextId = 0;

const notifications = ref<Notification[]>([]);

/**
 * Composable for managing toast-style notifications.
 * Shared state across all components that use this composable.
 */
export function useNotification() {
  function notify(type: Notification['type'], message: string, durationMs = 4000) {
    const id = nextId++;
    notifications.value.push({ id, type, message });

    setTimeout(() => {
      notifications.value = notifications.value.filter((n) => n.id !== id);
    }, durationMs);
  }

  function success(message: string) {
    notify('success', message);
  }

  function error(message: string) {
    notify('error', message);
  }

  function info(message: string) {
    notify('info', message);
  }

  return { notifications, notify, success, error, info };
}
