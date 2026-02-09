using System;

namespace System.Net.WebSockets
{
	// Token: 0x0200023B RID: 571
	public class WebSocketReceiveResult
	{
		// Token: 0x0600159B RID: 5531 RVA: 0x00070410 File Offset: 0x0006E610
		public WebSocketReceiveResult(int count, WebSocketMessageType messageType, bool endOfMessage) : this(count, messageType, endOfMessage, null, null)
		{
		}

		// Token: 0x0600159C RID: 5532 RVA: 0x00070430 File Offset: 0x0006E630
		public WebSocketReceiveResult(int count, WebSocketMessageType messageType, bool endOfMessage, WebSocketCloseStatus? closeStatus, string closeStatusDescription)
		{
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			this.Count = count;
			this.EndOfMessage = endOfMessage;
			this.MessageType = messageType;
			this.CloseStatus = closeStatus;
			this.CloseStatusDescription = closeStatusDescription;
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x0600159D RID: 5533 RVA: 0x0007046C File Offset: 0x0006E66C
		// (set) Token: 0x0600159E RID: 5534 RVA: 0x00070474 File Offset: 0x0006E674
		public int Count { get; private set; }

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x0600159F RID: 5535 RVA: 0x0007047D File Offset: 0x0006E67D
		// (set) Token: 0x060015A0 RID: 5536 RVA: 0x00070485 File Offset: 0x0006E685
		public bool EndOfMessage { get; private set; }

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x060015A1 RID: 5537 RVA: 0x0007048E File Offset: 0x0006E68E
		// (set) Token: 0x060015A2 RID: 5538 RVA: 0x00070496 File Offset: 0x0006E696
		public WebSocketMessageType MessageType { get; private set; }

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x060015A3 RID: 5539 RVA: 0x0007049F File Offset: 0x0006E69F
		// (set) Token: 0x060015A4 RID: 5540 RVA: 0x000704A7 File Offset: 0x0006E6A7
		public WebSocketCloseStatus? CloseStatus { get; private set; }

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x060015A5 RID: 5541 RVA: 0x000704B0 File Offset: 0x0006E6B0
		// (set) Token: 0x060015A6 RID: 5542 RVA: 0x000704B8 File Offset: 0x0006E6B8
		public string CloseStatusDescription { get; private set; }

		// Token: 0x060015A7 RID: 5543 RVA: 0x000704C1 File Offset: 0x0006E6C1
		internal WebSocketReceiveResult Copy(int count)
		{
			this.Count -= count;
			return new WebSocketReceiveResult(count, this.MessageType, this.Count == 0 && this.EndOfMessage, this.CloseStatus, this.CloseStatusDescription);
		}
	}
}
