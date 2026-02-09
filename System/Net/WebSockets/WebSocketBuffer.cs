using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace System.Net.WebSockets
{
	// Token: 0x02000231 RID: 561
	internal class WebSocketBuffer : IDisposable
	{
		// Token: 0x060014E4 RID: 5348 RVA: 0x0006D59C File Offset: 0x0006B79C
		private WebSocketBuffer(ArraySegment<byte> internalBuffer, int receiveBufferSize, int sendBufferSize)
		{
			this.m_ReceiveBufferSize = receiveBufferSize;
			this.m_SendBufferSize = sendBufferSize;
			this.m_InternalBuffer = internalBuffer;
			this.m_GCHandle = GCHandle.Alloc(internalBuffer.Array, GCHandleType.Pinned);
			int num = this.m_ReceiveBufferSize + this.m_SendBufferSize + 144;
			this.m_StartAddress = Marshal.UnsafeAddrOfPinnedArrayElement(internalBuffer.Array, internalBuffer.Offset).ToInt64();
			this.m_EndAddress = this.m_StartAddress + (long)num;
			this.m_NativeBuffer = new ArraySegment<byte>(internalBuffer.Array, internalBuffer.Offset, num);
			this.m_PayloadBuffer = new ArraySegment<byte>(internalBuffer.Array, this.m_NativeBuffer.Offset + this.m_NativeBuffer.Count, this.m_ReceiveBufferSize);
			this.m_PropertyBuffer = new ArraySegment<byte>(internalBuffer.Array, this.m_PayloadBuffer.Offset + this.m_PayloadBuffer.Count, WebSocketBuffer.s_PropertyBufferSize);
			this.m_SendBufferState = 0;
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x060014E5 RID: 5349 RVA: 0x0006D6A4 File Offset: 0x0006B8A4
		internal static int SizeOfUInt
		{
			get
			{
				return WebSocketBuffer.s_SizeOfUInt;
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x060014E6 RID: 5350 RVA: 0x0006D6AB File Offset: 0x0006B8AB
		public int ReceiveBufferSize
		{
			get
			{
				return this.m_ReceiveBufferSize;
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x060014E7 RID: 5351 RVA: 0x0006D6B3 File Offset: 0x0006B8B3
		public int SendBufferSize
		{
			get
			{
				return this.m_SendBufferSize;
			}
		}

		// Token: 0x060014E8 RID: 5352 RVA: 0x0006D6BB File Offset: 0x0006B8BB
		internal static WebSocketBuffer CreateClientBuffer(ArraySegment<byte> internalBuffer, int receiveBufferSize, int sendBufferSize)
		{
			return new WebSocketBuffer(internalBuffer, receiveBufferSize, WebSocketBuffer.GetNativeSendBufferSize(sendBufferSize, false));
		}

		// Token: 0x060014E9 RID: 5353 RVA: 0x0006D6CC File Offset: 0x0006B8CC
		internal static WebSocketBuffer CreateServerBuffer(ArraySegment<byte> internalBuffer, int receiveBufferSize)
		{
			int nativeSendBufferSize = WebSocketBuffer.GetNativeSendBufferSize(16, true);
			return new WebSocketBuffer(internalBuffer, receiveBufferSize, nativeSendBufferSize);
		}

		// Token: 0x060014EA RID: 5354 RVA: 0x0006D6EA File Offset: 0x0006B8EA
		public void Dispose(WebSocketState webSocketState)
		{
			if (Interlocked.CompareExchange(ref this.m_StateWhenDisposing, (int)webSocketState, -2147483648) != -2147483648)
			{
				return;
			}
			this.CleanUp();
		}

		// Token: 0x060014EB RID: 5355 RVA: 0x0006D70B File Offset: 0x0006B90B
		public void Dispose()
		{
			this.Dispose(WebSocketState.None);
		}

		// Token: 0x060014EC RID: 5356 RVA: 0x0006D714 File Offset: 0x0006B914
		internal WebSocketProtocolComponent.Property[] CreateProperties(bool useZeroMaskingKey)
		{
			this.ThrowIfDisposed();
			IntPtr intPtr = this.m_GCHandle.AddrOfPinnedObject();
			int num = this.m_PropertyBuffer.Offset;
			Marshal.WriteInt32(intPtr, num, this.m_ReceiveBufferSize);
			num += WebSocketBuffer.s_SizeOfUInt;
			Marshal.WriteInt32(intPtr, num, this.m_SendBufferSize);
			num += WebSocketBuffer.s_SizeOfUInt;
			Marshal.WriteIntPtr(intPtr, num, intPtr + this.m_InternalBuffer.Offset);
			num += IntPtr.Size;
			Marshal.WriteInt32(intPtr, num, useZeroMaskingKey ? 1 : 0);
			int num2 = useZeroMaskingKey ? 4 : 3;
			WebSocketProtocolComponent.Property[] array = new WebSocketProtocolComponent.Property[num2];
			num = this.m_PropertyBuffer.Offset;
			array[0] = new WebSocketProtocolComponent.Property
			{
				Type = WebSocketProtocolComponent.PropertyType.ReceiveBufferSize,
				PropertySize = (uint)WebSocketBuffer.s_SizeOfUInt,
				PropertyData = IntPtr.Add(intPtr, num)
			};
			num += WebSocketBuffer.s_SizeOfUInt;
			array[1] = new WebSocketProtocolComponent.Property
			{
				Type = WebSocketProtocolComponent.PropertyType.SendBufferSize,
				PropertySize = (uint)WebSocketBuffer.s_SizeOfUInt,
				PropertyData = IntPtr.Add(intPtr, num)
			};
			num += WebSocketBuffer.s_SizeOfUInt;
			array[2] = new WebSocketProtocolComponent.Property
			{
				Type = WebSocketProtocolComponent.PropertyType.AllocatedBuffer,
				PropertySize = (uint)this.m_NativeBuffer.Count,
				PropertyData = IntPtr.Add(intPtr, num)
			};
			num += IntPtr.Size;
			if (useZeroMaskingKey)
			{
				array[3] = new WebSocketProtocolComponent.Property
				{
					Type = WebSocketProtocolComponent.PropertyType.DisableMasking,
					PropertySize = (uint)WebSocketBuffer.s_SizeOfBool,
					PropertyData = IntPtr.Add(intPtr, num)
				};
			}
			return array;
		}

		// Token: 0x060014ED RID: 5357 RVA: 0x0006D8B4 File Offset: 0x0006BAB4
		internal void PinSendBuffer(ArraySegment<byte> payload, out bool bufferHasBeenPinned)
		{
			bufferHasBeenPinned = false;
			WebSocketHelpers.ValidateBuffer(payload.Array, payload.Offset, payload.Count);
			int num = Interlocked.Exchange(ref this.m_SendBufferState, 1);
			if (num != 0)
			{
				throw new AccessViolationException();
			}
			this.m_PinnedSendBuffer = payload;
			this.m_PinnedSendBufferHandle = GCHandle.Alloc(this.m_PinnedSendBuffer.Array, GCHandleType.Pinned);
			bufferHasBeenPinned = true;
			this.m_PinnedSendBufferStartAddress = Marshal.UnsafeAddrOfPinnedArrayElement(this.m_PinnedSendBuffer.Array, this.m_PinnedSendBuffer.Offset).ToInt64();
			this.m_PinnedSendBufferEndAddress = this.m_PinnedSendBufferStartAddress + (long)this.m_PinnedSendBuffer.Count;
		}

		// Token: 0x060014EE RID: 5358 RVA: 0x0006D957 File Offset: 0x0006BB57
		internal IntPtr ConvertPinnedSendPayloadToNative(ArraySegment<byte> payload)
		{
			return this.ConvertPinnedSendPayloadToNative(payload.Array, payload.Offset, payload.Count);
		}

		// Token: 0x060014EF RID: 5359 RVA: 0x0006D974 File Offset: 0x0006BB74
		internal IntPtr ConvertPinnedSendPayloadToNative(byte[] buffer, int offset, int count)
		{
			if (!this.IsPinnedSendPayloadBuffer(buffer, offset, count))
			{
				throw new AccessViolationException();
			}
			return new IntPtr(this.m_PinnedSendBufferStartAddress + (long)offset - (long)this.m_PinnedSendBuffer.Offset);
		}

		// Token: 0x060014F0 RID: 5360 RVA: 0x0006D9A4 File Offset: 0x0006BBA4
		internal ArraySegment<byte> ConvertPinnedSendPayloadFromNative(WebSocketProtocolComponent.Buffer buffer, WebSocketProtocolComponent.BufferType bufferType)
		{
			if (!this.IsPinnedSendPayloadBuffer(buffer, bufferType))
			{
				throw new AccessViolationException();
			}
			IntPtr intPtr;
			uint count;
			WebSocketBuffer.UnwrapWebSocketBuffer(buffer, bufferType, out intPtr, out count);
			int num = (int)(intPtr.ToInt64() - this.m_PinnedSendBufferStartAddress);
			return new ArraySegment<byte>(this.m_PinnedSendBuffer.Array, this.m_PinnedSendBuffer.Offset + num, (int)count);
		}

		// Token: 0x060014F1 RID: 5361 RVA: 0x0006D9FC File Offset: 0x0006BBFC
		private bool IsPinnedSendPayloadBuffer(byte[] buffer, int offset, int count)
		{
			return this.m_SendBufferState == 1 && (buffer == this.m_PinnedSendBuffer.Array && offset >= this.m_PinnedSendBuffer.Offset) && offset + count <= this.m_PinnedSendBuffer.Offset + this.m_PinnedSendBuffer.Count;
		}

		// Token: 0x060014F2 RID: 5362 RVA: 0x0006DA54 File Offset: 0x0006BC54
		internal bool IsPinnedSendPayloadBuffer(WebSocketProtocolComponent.Buffer buffer, WebSocketProtocolComponent.BufferType bufferType)
		{
			if (this.m_SendBufferState != 1)
			{
				return false;
			}
			IntPtr intPtr;
			uint num;
			WebSocketBuffer.UnwrapWebSocketBuffer(buffer, bufferType, out intPtr, out num);
			long num2 = intPtr.ToInt64();
			long num3 = num2 + (long)((ulong)num);
			return num2 >= this.m_PinnedSendBufferStartAddress && num3 >= this.m_PinnedSendBufferStartAddress && num2 <= this.m_PinnedSendBufferEndAddress && num3 <= this.m_PinnedSendBufferEndAddress;
		}

		// Token: 0x060014F3 RID: 5363 RVA: 0x0006DAB0 File Offset: 0x0006BCB0
		internal void ReleasePinnedSendBuffer()
		{
			int num = Interlocked.Exchange(ref this.m_SendBufferState, 0);
			if (num != 1)
			{
				return;
			}
			if (this.m_PinnedSendBufferHandle.IsAllocated)
			{
				this.m_PinnedSendBufferHandle.Free();
			}
			this.m_PinnedSendBuffer = WebSocketHelpers.EmptyPayload;
		}

		// Token: 0x060014F4 RID: 5364 RVA: 0x0006DAF4 File Offset: 0x0006BCF4
		internal void BufferPayload(ArraySegment<byte> payload, int unconsumedDataOffset, WebSocketMessageType messageType, bool endOfMessage)
		{
			this.ThrowIfDisposed();
			int count = payload.Count - unconsumedDataOffset;
			Buffer.BlockCopy(payload.Array, payload.Offset + unconsumedDataOffset, this.m_PayloadBuffer.Array, this.m_PayloadBuffer.Offset, count);
			this.m_BufferedPayloadReceiveResult = new WebSocketReceiveResult(count, messageType, endOfMessage);
		}

		// Token: 0x060014F5 RID: 5365 RVA: 0x0006DB54 File Offset: 0x0006BD54
		internal bool ReceiveFromBufferedPayload(ArraySegment<byte> buffer, out WebSocketReceiveResult receiveResult)
		{
			this.ThrowIfDisposed();
			int num = Math.Min(buffer.Count, this.m_BufferedPayloadReceiveResult.Count);
			receiveResult = this.m_BufferedPayloadReceiveResult.Copy(num);
			Buffer.BlockCopy(this.m_PayloadBuffer.Array, this.m_PayloadBuffer.Offset + this.m_PayloadOffset, buffer.Array, buffer.Offset, num);
			bool result;
			if (this.m_BufferedPayloadReceiveResult.Count == 0)
			{
				this.m_PayloadOffset = 0;
				this.m_BufferedPayloadReceiveResult = null;
				result = false;
			}
			else
			{
				this.m_PayloadOffset += num;
				result = true;
			}
			return result;
		}

		// Token: 0x060014F6 RID: 5366 RVA: 0x0006DC04 File Offset: 0x0006BE04
		internal ArraySegment<byte> ConvertNativeBuffer(WebSocketProtocolComponent.Action action, WebSocketProtocolComponent.Buffer buffer, WebSocketProtocolComponent.BufferType bufferType)
		{
			this.ThrowIfDisposed();
			IntPtr intPtr;
			uint num;
			WebSocketBuffer.UnwrapWebSocketBuffer(buffer, bufferType, out intPtr, out num);
			if (intPtr == IntPtr.Zero)
			{
				return WebSocketHelpers.EmptyPayload;
			}
			if (this.IsNativeBuffer(intPtr, num))
			{
				return new ArraySegment<byte>(this.m_InternalBuffer.Array, this.GetOffset(intPtr), (int)num);
			}
			throw new AccessViolationException();
		}

		// Token: 0x060014F7 RID: 5367 RVA: 0x0006DC60 File Offset: 0x0006BE60
		internal void ConvertCloseBuffer(WebSocketProtocolComponent.Action action, WebSocketProtocolComponent.Buffer buffer, out WebSocketCloseStatus closeStatus, out string reason)
		{
			this.ThrowIfDisposed();
			closeStatus = (WebSocketCloseStatus)buffer.CloseStatus.CloseStatus;
			IntPtr intPtr;
			uint num;
			WebSocketBuffer.UnwrapWebSocketBuffer(buffer, (WebSocketProtocolComponent.BufferType)2147483652U, out intPtr, out num);
			if (intPtr == IntPtr.Zero)
			{
				reason = null;
				return;
			}
			if (this.IsNativeBuffer(intPtr, num))
			{
				ArraySegment<byte> arraySegment = new ArraySegment<byte>(this.m_InternalBuffer.Array, this.GetOffset(intPtr), (int)num);
				reason = Encoding.UTF8.GetString(arraySegment.Array, arraySegment.Offset, arraySegment.Count);
				return;
			}
			throw new AccessViolationException();
		}

		// Token: 0x060014F8 RID: 5368 RVA: 0x0006DCF4 File Offset: 0x0006BEF4
		internal void ValidateNativeBuffers(WebSocketProtocolComponent.Action action, WebSocketProtocolComponent.BufferType bufferType, WebSocketProtocolComponent.Buffer[] dataBuffers, uint dataBufferCount)
		{
			this.ThrowIfDisposed();
			if ((ulong)dataBufferCount > (ulong)((long)dataBuffers.Length))
			{
				throw new AccessViolationException();
			}
			int num = dataBuffers.Length;
			bool flag = action == WebSocketProtocolComponent.Action.IndicateSendComplete || action == WebSocketProtocolComponent.Action.SendToNetwork;
			if (flag)
			{
				num = (int)dataBufferCount;
			}
			bool flag2 = false;
			for (int i = 0; i < num; i++)
			{
				WebSocketProtocolComponent.Buffer buffer = dataBuffers[i];
				IntPtr intPtr;
				uint num2;
				WebSocketBuffer.UnwrapWebSocketBuffer(buffer, bufferType, out intPtr, out num2);
				if (!(intPtr == IntPtr.Zero))
				{
					flag2 = true;
					bool flag3 = this.IsPinnedSendPayloadBuffer(buffer, bufferType);
					if ((ulong)num2 > (ulong)((long)this.GetMaxBufferSize()) && (!flag || !flag3))
					{
						throw new AccessViolationException();
					}
					if (!flag3 && !this.IsNativeBuffer(intPtr, num2))
					{
						throw new AccessViolationException();
					}
				}
			}
			if (flag2 || action == WebSocketProtocolComponent.Action.NoAction || action != WebSocketProtocolComponent.Action.IndicateReceiveComplete)
			{
			}
		}

		// Token: 0x060014F9 RID: 5369 RVA: 0x0006DDA7 File Offset: 0x0006BFA7
		private static int GetNativeSendBufferSize(int sendBufferSize, bool isServerBuffer)
		{
			if (!isServerBuffer)
			{
				return sendBufferSize;
			}
			return 16;
		}

		// Token: 0x060014FA RID: 5370 RVA: 0x0006DDB0 File Offset: 0x0006BFB0
		internal static void UnwrapWebSocketBuffer(WebSocketProtocolComponent.Buffer buffer, WebSocketProtocolComponent.BufferType bufferType, out IntPtr bufferData, out uint bufferLength)
		{
			bufferData = IntPtr.Zero;
			bufferLength = 0U;
			if (bufferType != WebSocketProtocolComponent.BufferType.None)
			{
				switch (bufferType)
				{
				case (WebSocketProtocolComponent.BufferType)2147483648U:
				case (WebSocketProtocolComponent.BufferType)2147483649U:
				case (WebSocketProtocolComponent.BufferType)2147483650U:
				case (WebSocketProtocolComponent.BufferType)2147483651U:
				case (WebSocketProtocolComponent.BufferType)2147483653U:
				case (WebSocketProtocolComponent.BufferType)2147483654U:
					break;
				case (WebSocketProtocolComponent.BufferType)2147483652U:
					bufferData = buffer.CloseStatus.ReasonData;
					bufferLength = buffer.CloseStatus.ReasonLength;
					return;
				default:
					return;
				}
			}
			bufferData = buffer.Data.BufferData;
			bufferLength = buffer.Data.BufferLength;
		}

		// Token: 0x060014FB RID: 5371 RVA: 0x0006DE28 File Offset: 0x0006C028
		private void ThrowIfDisposed()
		{
			int stateWhenDisposing = this.m_StateWhenDisposing;
			if (stateWhenDisposing == -2147483648)
			{
				return;
			}
			if (stateWhenDisposing - 5 > 1)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			throw new WebSocketException(WebSocketError.InvalidState, SR.GetString("net_WebSockets_InvalidState_ClosedOrAborted", new object[]
			{
				typeof(WebSocketBase),
				this.m_StateWhenDisposing
			}));
		}

		// Token: 0x060014FC RID: 5372 RVA: 0x0006DE90 File Offset: 0x0006C090
		[Conditional("DEBUG")]
		[Conditional("CONTRACTS_FULL")]
		private void ValidateBufferedPayload()
		{
		}

		// Token: 0x060014FD RID: 5373 RVA: 0x0006DE94 File Offset: 0x0006C094
		private int GetOffset(IntPtr pBuffer)
		{
			return (int)(pBuffer.ToInt64() - this.m_StartAddress + (long)this.m_InternalBuffer.Offset);
		}

		// Token: 0x060014FE RID: 5374 RVA: 0x0006DEC2 File Offset: 0x0006C0C2
		private int GetMaxBufferSize()
		{
			return Math.Max(this.m_ReceiveBufferSize, this.m_SendBufferSize);
		}

		// Token: 0x060014FF RID: 5375 RVA: 0x0006DED8 File Offset: 0x0006C0D8
		internal bool IsInternalBuffer(byte[] buffer, int offset, int count)
		{
			return buffer == this.m_NativeBuffer.Array && offset >= this.m_NativeBuffer.Offset && offset + count <= this.m_NativeBuffer.Offset + this.m_NativeBuffer.Count;
		}

		// Token: 0x06001500 RID: 5376 RVA: 0x0006DF30 File Offset: 0x0006C130
		internal IntPtr ToIntPtr(int offset)
		{
			return new IntPtr(this.m_StartAddress + (long)offset - (long)this.m_InternalBuffer.Offset);
		}

		// Token: 0x06001501 RID: 5377 RVA: 0x0006DF5C File Offset: 0x0006C15C
		private bool IsNativeBuffer(IntPtr pBuffer, uint bufferSize)
		{
			long num = pBuffer.ToInt64();
			long num2 = (long)((ulong)bufferSize + (ulong)num);
			return num >= this.m_StartAddress && num <= this.m_EndAddress && num2 >= this.m_StartAddress && num2 <= this.m_EndAddress;
		}

		// Token: 0x06001502 RID: 5378 RVA: 0x0006DFA0 File Offset: 0x0006C1A0
		private void CleanUp()
		{
			if (this.m_GCHandle.IsAllocated)
			{
				this.m_GCHandle.Free();
			}
			this.ReleasePinnedSendBuffer();
		}

		// Token: 0x06001503 RID: 5379 RVA: 0x0006DFD4 File Offset: 0x0006C1D4
		internal static ArraySegment<byte> CreateInternalBufferArraySegment(int receiveBufferSize, int sendBufferSize, bool isServerBuffer)
		{
			int internalBufferSize = WebSocketBuffer.GetInternalBufferSize(receiveBufferSize, sendBufferSize, isServerBuffer);
			return new ArraySegment<byte>(new byte[internalBufferSize]);
		}

		// Token: 0x06001504 RID: 5380 RVA: 0x0006DFF8 File Offset: 0x0006C1F8
		internal static void Validate(int count, int receiveBufferSize, int sendBufferSize, bool isServerBuffer)
		{
			int internalBufferSize = WebSocketBuffer.GetInternalBufferSize(receiveBufferSize, sendBufferSize, isServerBuffer);
			if (count < internalBufferSize)
			{
				throw new ArgumentOutOfRangeException("internalBuffer", SR.GetString("net_WebSockets_ArgumentOutOfRange_InternalBuffer", new object[]
				{
					internalBufferSize
				}));
			}
		}

		// Token: 0x06001505 RID: 5381 RVA: 0x0006E038 File Offset: 0x0006C238
		private static int GetInternalBufferSize(int receiveBufferSize, int sendBufferSize, bool isServerBuffer)
		{
			int nativeSendBufferSize = WebSocketBuffer.GetNativeSendBufferSize(sendBufferSize, isServerBuffer);
			return 2 * receiveBufferSize + nativeSendBufferSize + 144 + WebSocketBuffer.s_PropertyBufferSize;
		}

		// Token: 0x04001656 RID: 5718
		private const int NativeOverheadBufferSize = 144;

		// Token: 0x04001657 RID: 5719
		internal const int MinSendBufferSize = 16;

		// Token: 0x04001658 RID: 5720
		internal const int MinReceiveBufferSize = 256;

		// Token: 0x04001659 RID: 5721
		internal const int MaxBufferSize = 65536;

		// Token: 0x0400165A RID: 5722
		private static readonly int s_SizeOfUInt = Marshal.SizeOf(typeof(uint));

		// Token: 0x0400165B RID: 5723
		private static readonly int s_SizeOfBool = Marshal.SizeOf(typeof(bool));

		// Token: 0x0400165C RID: 5724
		private static readonly int s_PropertyBufferSize = 2 * WebSocketBuffer.s_SizeOfUInt + WebSocketBuffer.s_SizeOfBool + IntPtr.Size;

		// Token: 0x0400165D RID: 5725
		private readonly int m_ReceiveBufferSize;

		// Token: 0x0400165E RID: 5726
		private readonly long m_StartAddress;

		// Token: 0x0400165F RID: 5727
		private readonly long m_EndAddress;

		// Token: 0x04001660 RID: 5728
		private readonly GCHandle m_GCHandle;

		// Token: 0x04001661 RID: 5729
		private readonly ArraySegment<byte> m_InternalBuffer;

		// Token: 0x04001662 RID: 5730
		private readonly ArraySegment<byte> m_NativeBuffer;

		// Token: 0x04001663 RID: 5731
		private readonly ArraySegment<byte> m_PayloadBuffer;

		// Token: 0x04001664 RID: 5732
		private readonly ArraySegment<byte> m_PropertyBuffer;

		// Token: 0x04001665 RID: 5733
		private readonly int m_SendBufferSize;

		// Token: 0x04001666 RID: 5734
		private volatile int m_PayloadOffset;

		// Token: 0x04001667 RID: 5735
		private volatile WebSocketReceiveResult m_BufferedPayloadReceiveResult;

		// Token: 0x04001668 RID: 5736
		private long m_PinnedSendBufferStartAddress;

		// Token: 0x04001669 RID: 5737
		private long m_PinnedSendBufferEndAddress;

		// Token: 0x0400166A RID: 5738
		private ArraySegment<byte> m_PinnedSendBuffer;

		// Token: 0x0400166B RID: 5739
		private GCHandle m_PinnedSendBufferHandle;

		// Token: 0x0400166C RID: 5740
		private int m_StateWhenDisposing = int.MinValue;

		// Token: 0x0400166D RID: 5741
		private int m_SendBufferState;

		// Token: 0x02000777 RID: 1911
		private static class SendBufferState
		{
			// Token: 0x040032A4 RID: 12964
			public const int None = 0;

			// Token: 0x040032A5 RID: 12965
			public const int SendPayloadSpecified = 1;
		}
	}
}
