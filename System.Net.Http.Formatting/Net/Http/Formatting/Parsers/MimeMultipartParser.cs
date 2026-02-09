using System;
using System.Net.Http.Properties;
using System.Text;
using System.Web.Http;

namespace System.Net.Http.Formatting.Parsers
{
	// Token: 0x02000060 RID: 96
	internal class MimeMultipartParser
	{
		// Token: 0x060002E8 RID: 744 RVA: 0x0000D438 File Offset: 0x0000B638
		public MimeMultipartParser(string boundary, long maxMessageSize)
		{
			if (maxMessageSize < 10L)
			{
				throw Error.ArgumentMustBeGreaterThanOrEqualTo("maxMessageSize", maxMessageSize, 10);
			}
			if (string.IsNullOrWhiteSpace(boundary))
			{
				throw Error.ArgumentNull("boundary");
			}
			if (boundary.Length > 246)
			{
				throw Error.ArgumentMustBeLessThanOrEqualTo("boundary", boundary.Length, 246);
			}
			if (boundary.EndsWith(" ", StringComparison.Ordinal))
			{
				throw Error.Argument("boundary", Resources.MimeMultipartParserBadBoundary, new object[0]);
			}
			this._maxMessageSize = maxMessageSize;
			this._boundary = boundary;
			this._currentBoundary = new MimeMultipartParser.CurrentBodyPartStore(this._boundary);
			this._bodyPartState = MimeMultipartParser.BodyPartState.AfterFirstLineFeed;
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0000D4F4 File Offset: 0x0000B6F4
		public MimeMultipartParser.State ParseBuffer(byte[] buffer, int bytesReady, ref int bytesConsumed, out ArraySegment<byte> remainingBodyPart, out ArraySegment<byte> bodyPart, out bool isFinalBodyPart)
		{
			if (buffer == null)
			{
				throw Error.ArgumentNull("buffer");
			}
			MimeMultipartParser.State state = MimeMultipartParser.State.NeedMoreData;
			remainingBodyPart = MimeMultipartParser._emptyBodyPart;
			bodyPart = MimeMultipartParser._emptyBodyPart;
			isFinalBodyPart = false;
			if (bytesConsumed >= bytesReady)
			{
				return state;
			}
			try
			{
				state = MimeMultipartParser.ParseBodyPart(buffer, bytesReady, ref bytesConsumed, ref this._bodyPartState, this._maxMessageSize, ref this._totalBytesConsumed, this._currentBoundary);
			}
			catch (Exception)
			{
				state = MimeMultipartParser.State.Invalid;
			}
			remainingBodyPart = this._currentBoundary.GetDiscardedBoundary();
			bodyPart = this._currentBoundary.BodyPart;
			if (state == MimeMultipartParser.State.BodyPartCompleted)
			{
				isFinalBodyPart = this._currentBoundary.IsFinal;
				this._currentBoundary.ClearAll();
			}
			else
			{
				this._currentBoundary.ClearBodyPart();
			}
			return state;
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0000D5BC File Offset: 0x0000B7BC
		private static MimeMultipartParser.State ParseBodyPart(byte[] buffer, int bytesReady, ref int bytesConsumed, ref MimeMultipartParser.BodyPartState bodyPartState, long maximumMessageLength, ref long totalBytesConsumed, MimeMultipartParser.CurrentBodyPartStore currentBodyPart)
		{
			int num = bytesConsumed;
			MimeMultipartParser.State state = MimeMultipartParser.State.DataTooBig;
			long num2 = (maximumMessageLength <= 0L) ? long.MaxValue : (maximumMessageLength - totalBytesConsumed + (long)bytesConsumed);
			if ((long)bytesReady < num2)
			{
				state = MimeMultipartParser.State.NeedMoreData;
				num2 = (long)bytesReady;
			}
			currentBodyPart.ResetBoundaryOffset();
			switch (bodyPartState)
			{
			case MimeMultipartParser.BodyPartState.BodyPart:
				break;
			case MimeMultipartParser.BodyPartState.AfterFirstCarriageReturn:
				goto IL_92;
			case MimeMultipartParser.BodyPartState.AfterFirstLineFeed:
				goto IL_C4;
			case MimeMultipartParser.BodyPartState.AfterFirstDash:
				goto IL_128;
			case MimeMultipartParser.BodyPartState.Boundary:
				goto IL_15D;
			case MimeMultipartParser.BodyPartState.AfterSecondCarriageReturn:
				goto IL_1D8;
			default:
				goto IL_21E;
			}
			IL_6C:
			while (buffer[bytesConsumed] != 13)
			{
				if ((long)(++bytesConsumed) == num2)
				{
					goto IL_21E;
				}
			}
			currentBodyPart.AppendBoundary(13);
			bodyPartState = MimeMultipartParser.BodyPartState.AfterFirstCarriageReturn;
			if ((long)(++bytesConsumed) == num2)
			{
				goto IL_21E;
			}
			IL_92:
			if (buffer[bytesConsumed] != 10)
			{
				currentBodyPart.ResetBoundary();
				bodyPartState = MimeMultipartParser.BodyPartState.BodyPart;
				goto IL_6C;
			}
			currentBodyPart.AppendBoundary(10);
			bodyPartState = MimeMultipartParser.BodyPartState.AfterFirstLineFeed;
			if ((long)(++bytesConsumed) == num2)
			{
				goto IL_21E;
			}
			IL_C4:
			if (buffer[bytesConsumed] == 13)
			{
				currentBodyPart.ResetBoundary();
				currentBodyPart.AppendBoundary(13);
				bodyPartState = MimeMultipartParser.BodyPartState.AfterFirstCarriageReturn;
				if ((long)(++bytesConsumed) == num2)
				{
					goto IL_21E;
				}
				goto IL_92;
			}
			else
			{
				if (buffer[bytesConsumed] != 45)
				{
					currentBodyPart.ResetBoundary();
					bodyPartState = MimeMultipartParser.BodyPartState.BodyPart;
					goto IL_6C;
				}
				currentBodyPart.AppendBoundary(45);
				bodyPartState = MimeMultipartParser.BodyPartState.AfterFirstDash;
				if ((long)(++bytesConsumed) == num2)
				{
					goto IL_21E;
				}
			}
			IL_128:
			if (buffer[bytesConsumed] != 45)
			{
				currentBodyPart.ResetBoundary();
				bodyPartState = MimeMultipartParser.BodyPartState.BodyPart;
				goto IL_6C;
			}
			currentBodyPart.AppendBoundary(45);
			bodyPartState = MimeMultipartParser.BodyPartState.Boundary;
			if ((long)(++bytesConsumed) == num2)
			{
				goto IL_21E;
			}
			IL_15D:
			int num3 = bytesConsumed;
			while (buffer[bytesConsumed] != 13)
			{
				if ((long)(++bytesConsumed) == num2)
				{
					if (!currentBodyPart.AppendBoundary(buffer, num3, bytesConsumed - num3))
					{
						currentBodyPart.ResetBoundary();
						bodyPartState = MimeMultipartParser.BodyPartState.BodyPart;
						goto IL_21E;
					}
					goto IL_21E;
				}
			}
			if (bytesConsumed > num3 && !currentBodyPart.AppendBoundary(buffer, num3, bytesConsumed - num3))
			{
				currentBodyPart.ResetBoundary();
				bodyPartState = MimeMultipartParser.BodyPartState.BodyPart;
				goto IL_6C;
			}
			currentBodyPart.AppendBoundary(13);
			bodyPartState = MimeMultipartParser.BodyPartState.AfterSecondCarriageReturn;
			if ((long)(++bytesConsumed) == num2)
			{
				goto IL_21E;
			}
			IL_1D8:
			if (buffer[bytesConsumed] != 10)
			{
				currentBodyPart.ResetBoundary();
				bodyPartState = MimeMultipartParser.BodyPartState.BodyPart;
				goto IL_6C;
			}
			currentBodyPart.AppendBoundary(10);
			bytesConsumed++;
			bodyPartState = MimeMultipartParser.BodyPartState.BodyPart;
			if (currentBodyPart.IsBoundaryValid())
			{
				state = MimeMultipartParser.State.BodyPartCompleted;
			}
			else
			{
				currentBodyPart.ResetBoundary();
				if ((long)bytesConsumed != num2)
				{
					goto IL_6C;
				}
			}
			IL_21E:
			if (num < bytesConsumed)
			{
				int boundaryDelta = currentBodyPart.BoundaryDelta;
				if (boundaryDelta > 0 && state != MimeMultipartParser.State.BodyPartCompleted)
				{
					currentBodyPart.HasPotentialBoundaryLeftOver = true;
				}
				int count = bytesConsumed - num - boundaryDelta;
				currentBodyPart.BodyPart = new ArraySegment<byte>(buffer, num, count);
			}
			totalBytesConsumed += (long)(bytesConsumed - num);
			return state;
		}

		// Token: 0x0400013F RID: 319
		internal const int MinMessageSize = 10;

		// Token: 0x04000140 RID: 320
		private const int MaxBoundarySize = 256;

		// Token: 0x04000141 RID: 321
		private const byte HTAB = 9;

		// Token: 0x04000142 RID: 322
		private const byte SP = 32;

		// Token: 0x04000143 RID: 323
		private const byte CR = 13;

		// Token: 0x04000144 RID: 324
		private const byte LF = 10;

		// Token: 0x04000145 RID: 325
		private const byte Dash = 45;

		// Token: 0x04000146 RID: 326
		private static readonly ArraySegment<byte> _emptyBodyPart = new ArraySegment<byte>(new byte[0]);

		// Token: 0x04000147 RID: 327
		private long _totalBytesConsumed;

		// Token: 0x04000148 RID: 328
		private long _maxMessageSize;

		// Token: 0x04000149 RID: 329
		private MimeMultipartParser.BodyPartState _bodyPartState;

		// Token: 0x0400014A RID: 330
		private string _boundary;

		// Token: 0x0400014B RID: 331
		private MimeMultipartParser.CurrentBodyPartStore _currentBoundary;

		// Token: 0x02000061 RID: 97
		private enum BodyPartState
		{
			// Token: 0x0400014D RID: 333
			BodyPart,
			// Token: 0x0400014E RID: 334
			AfterFirstCarriageReturn,
			// Token: 0x0400014F RID: 335
			AfterFirstLineFeed,
			// Token: 0x04000150 RID: 336
			AfterFirstDash,
			// Token: 0x04000151 RID: 337
			Boundary,
			// Token: 0x04000152 RID: 338
			AfterSecondCarriageReturn
		}

		// Token: 0x02000062 RID: 98
		private enum MessageState
		{
			// Token: 0x04000154 RID: 340
			Boundary,
			// Token: 0x04000155 RID: 341
			BodyPart,
			// Token: 0x04000156 RID: 342
			CloseDelimiter
		}

		// Token: 0x02000063 RID: 99
		public enum State
		{
			// Token: 0x04000158 RID: 344
			NeedMoreData,
			// Token: 0x04000159 RID: 345
			BodyPartCompleted,
			// Token: 0x0400015A RID: 346
			Invalid,
			// Token: 0x0400015B RID: 347
			DataTooBig
		}

		// Token: 0x02000064 RID: 100
		private class CurrentBodyPartStore
		{
			// Token: 0x060002EC RID: 748 RVA: 0x0000D840 File Offset: 0x0000BA40
			public CurrentBodyPartStore(string referenceBoundary)
			{
				this._referenceBoundary[0] = 13;
				this._referenceBoundary[1] = 10;
				this._referenceBoundary[2] = 45;
				this._referenceBoundary[3] = 45;
				this._referenceBoundaryLength = 4 + Encoding.UTF8.GetBytes(referenceBoundary, 0, referenceBoundary.Length, this._referenceBoundary, 4);
				this._boundary[0] = 13;
				this._boundary[1] = 10;
				this._boundaryLength = 2;
			}

			// Token: 0x170000AC RID: 172
			// (get) Token: 0x060002ED RID: 749 RVA: 0x0000D8F9 File Offset: 0x0000BAF9
			// (set) Token: 0x060002EE RID: 750 RVA: 0x0000D901 File Offset: 0x0000BB01
			public bool HasPotentialBoundaryLeftOver { get; set; }

			// Token: 0x170000AD RID: 173
			// (get) Token: 0x060002EF RID: 751 RVA: 0x0000D90A File Offset: 0x0000BB0A
			public int BoundaryDelta
			{
				get
				{
					if (this._boundaryLength - this._boundaryOffset <= 0)
					{
						return this._boundaryLength;
					}
					return this._boundaryLength - this._boundaryOffset;
				}
			}

			// Token: 0x170000AE RID: 174
			// (get) Token: 0x060002F0 RID: 752 RVA: 0x0000D930 File Offset: 0x0000BB30
			// (set) Token: 0x060002F1 RID: 753 RVA: 0x0000D938 File Offset: 0x0000BB38
			public ArraySegment<byte> BodyPart
			{
				get
				{
					return this._bodyPart;
				}
				set
				{
					this._bodyPart = value;
				}
			}

			// Token: 0x170000AF RID: 175
			// (get) Token: 0x060002F2 RID: 754 RVA: 0x0000D941 File Offset: 0x0000BB41
			public bool IsFinal
			{
				get
				{
					return this._isFinal;
				}
			}

			// Token: 0x060002F3 RID: 755 RVA: 0x0000D949 File Offset: 0x0000BB49
			public void ResetBoundaryOffset()
			{
				this._boundaryOffset = this._boundaryLength;
			}

			// Token: 0x060002F4 RID: 756 RVA: 0x0000D958 File Offset: 0x0000BB58
			public void ResetBoundary()
			{
				if (this.HasPotentialBoundaryLeftOver)
				{
					Buffer.BlockCopy(this._boundary, 0, this._boundaryStore, 0, this._boundaryOffset);
					this._boundaryStoreLength = this._boundaryOffset;
					this.HasPotentialBoundaryLeftOver = false;
					this._releaseDiscardedBoundary = true;
				}
				this._boundaryLength = 0;
				this._boundaryOffset = 0;
			}

			// Token: 0x060002F5 RID: 757 RVA: 0x0000D9B0 File Offset: 0x0000BBB0
			public void AppendBoundary(byte data)
			{
				this._boundary[this._boundaryLength++] = data;
			}

			// Token: 0x060002F6 RID: 758 RVA: 0x0000D9D8 File Offset: 0x0000BBD8
			public bool AppendBoundary(byte[] data, int offset, int count)
			{
				if (this._boundaryLength + count > this._referenceBoundaryLength + 6)
				{
					return false;
				}
				int i = this._boundaryLength;
				Buffer.BlockCopy(data, offset, this._boundary, this._boundaryLength, count);
				this._boundaryLength += count;
				int num = Math.Min(this._boundaryLength, this._referenceBoundaryLength);
				while (i < num)
				{
					if (this._boundary[i] != this._referenceBoundary[i])
					{
						return false;
					}
					i++;
				}
				return true;
			}

			// Token: 0x060002F7 RID: 759 RVA: 0x0000DA54 File Offset: 0x0000BC54
			public ArraySegment<byte> GetDiscardedBoundary()
			{
				if (this._boundaryStoreLength > 0 && this._releaseDiscardedBoundary)
				{
					ArraySegment<byte> result = new ArraySegment<byte>(this._boundaryStore, 0, this._boundaryStoreLength);
					this._boundaryStoreLength = 0;
					return result;
				}
				return MimeMultipartParser._emptyBodyPart;
			}

			// Token: 0x060002F8 RID: 760 RVA: 0x0000DA94 File Offset: 0x0000BC94
			public bool IsBoundaryValid()
			{
				int num = 0;
				if (this._isFirst)
				{
					num = 2;
				}
				int i;
				for (i = num; i < this._referenceBoundaryLength; i++)
				{
					if (this._boundary[i] != this._referenceBoundary[i])
					{
						return false;
					}
				}
				bool isFinal = false;
				if (this._boundary[i] == 45 && this._boundary[i + 1] == 45)
				{
					isFinal = true;
					i += 2;
				}
				while (i < this._boundaryLength - 2)
				{
					if (this._boundary[i] != 32 && this._boundary[i] != 9)
					{
						return false;
					}
					i++;
				}
				this._isFinal = isFinal;
				this._isFirst = false;
				return true;
			}

			// Token: 0x060002F9 RID: 761 RVA: 0x0000DB2E File Offset: 0x0000BD2E
			public void ClearBodyPart()
			{
				this.BodyPart = MimeMultipartParser._emptyBodyPart;
			}

			// Token: 0x060002FA RID: 762 RVA: 0x0000DB3B File Offset: 0x0000BD3B
			public void ClearAll()
			{
				this._releaseDiscardedBoundary = false;
				this.HasPotentialBoundaryLeftOver = false;
				this._boundaryLength = 0;
				this._boundaryOffset = 0;
				this._boundaryStoreLength = 0;
				this._isFinal = false;
				this.ClearBodyPart();
			}

			// Token: 0x0400015C RID: 348
			private const int InitialOffset = 2;

			// Token: 0x0400015D RID: 349
			private byte[] _boundaryStore = new byte[256];

			// Token: 0x0400015E RID: 350
			private int _boundaryStoreLength;

			// Token: 0x0400015F RID: 351
			private byte[] _referenceBoundary = new byte[256];

			// Token: 0x04000160 RID: 352
			private int _referenceBoundaryLength;

			// Token: 0x04000161 RID: 353
			private byte[] _boundary = new byte[256];

			// Token: 0x04000162 RID: 354
			private int _boundaryLength;

			// Token: 0x04000163 RID: 355
			private ArraySegment<byte> _bodyPart = MimeMultipartParser._emptyBodyPart;

			// Token: 0x04000164 RID: 356
			private bool _isFinal;

			// Token: 0x04000165 RID: 357
			private bool _isFirst = true;

			// Token: 0x04000166 RID: 358
			private bool _releaseDiscardedBoundary;

			// Token: 0x04000167 RID: 359
			private int _boundaryOffset;
		}
	}
}
