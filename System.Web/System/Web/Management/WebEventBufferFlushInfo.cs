using System;

namespace System.Web.Management
{
	// Token: 0x02000181 RID: 385
	public sealed class WebEventBufferFlushInfo
	{
		// Token: 0x06001504 RID: 5380 RVA: 0x000400AD File Offset: 0x0003E2AD
		internal WebEventBufferFlushInfo(WebBaseEventCollection events, EventNotificationType notificationType, int notificationSequence, DateTime lastNotification, int eventsDiscardedSinceLastNotification, int eventsInBuffer)
		{
			this._events = events;
			this._notificationType = notificationType;
			this._notificationSequence = notificationSequence;
			this._lastNotification = lastNotification;
			this._eventsDiscardedSinceLastNotification = eventsDiscardedSinceLastNotification;
			this._eventsInBuffer = eventsInBuffer;
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06001505 RID: 5381 RVA: 0x000400E2 File Offset: 0x0003E2E2
		public WebBaseEventCollection Events
		{
			get
			{
				return this._events;
			}
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06001506 RID: 5382 RVA: 0x000400EA File Offset: 0x0003E2EA
		public DateTime LastNotificationUtc
		{
			get
			{
				return this._lastNotification;
			}
		}

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06001507 RID: 5383 RVA: 0x000400F2 File Offset: 0x0003E2F2
		public int EventsDiscardedSinceLastNotification
		{
			get
			{
				return this._eventsDiscardedSinceLastNotification;
			}
		}

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06001508 RID: 5384 RVA: 0x000400FA File Offset: 0x0003E2FA
		public int EventsInBuffer
		{
			get
			{
				return this._eventsInBuffer;
			}
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06001509 RID: 5385 RVA: 0x00040102 File Offset: 0x0003E302
		public int NotificationSequence
		{
			get
			{
				return this._notificationSequence;
			}
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x0600150A RID: 5386 RVA: 0x0004010A File Offset: 0x0003E30A
		public EventNotificationType NotificationType
		{
			get
			{
				return this._notificationType;
			}
		}

		// Token: 0x040015AE RID: 5550
		private WebBaseEventCollection _events;

		// Token: 0x040015AF RID: 5551
		private DateTime _lastNotification;

		// Token: 0x040015B0 RID: 5552
		private int _eventsDiscardedSinceLastNotification;

		// Token: 0x040015B1 RID: 5553
		private int _eventsInBuffer;

		// Token: 0x040015B2 RID: 5554
		private int _notificationSequence;

		// Token: 0x040015B3 RID: 5555
		private EventNotificationType _notificationType;
	}
}
