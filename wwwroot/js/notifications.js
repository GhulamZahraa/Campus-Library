(() => {
  const list = document.getElementById('notificationList');
  const dot = document.getElementById('notificationDot');
  const stack = document.getElementById('campusToastStack');
  if (typeof signalR === 'undefined') return;
  const connection = new signalR.HubConnectionBuilder().withUrl('/hubs/notifications').withAutomaticReconnect().build();
  const notify = message => {
    if (list) {
      if (list.textContent.trim() === "You're all caught up.") list.textContent = '';
      const item = document.createElement('div'); item.className = 'py-2 border-bottom small'; item.textContent = message; list.prepend(item);
    }
    dot?.classList.remove('d-none');
    if (stack) {
      const toast = document.createElement('div'); toast.className = 'campus-toast';
      const icon = document.createElement('span'); icon.className = 'toast-icon'; icon.textContent = '💌';
      const body = document.createElement('div'); const title = document.createElement('strong'); title.textContent = 'A little library update';
      const text = document.createElement('p'); text.textContent = message; body.append(title,text);
      const close = document.createElement('button'); close.type = 'button'; close.setAttribute('aria-label','Dismiss notification'); close.textContent = '×'; close.addEventListener('click',()=>toast.remove());
      toast.append(icon,body,close); stack.append(toast); window.setTimeout(()=>toast.remove(),9000);
    }
  };
  connection.on('ReceiveNotification', notify);
  connection.start().catch(error => console.error('CampusLib notifications connection failed:', error));
})();
