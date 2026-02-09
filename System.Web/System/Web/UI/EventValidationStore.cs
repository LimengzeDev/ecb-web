using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Web.Security.Cryptography;

namespace System.Web.UI
{
	// Token: 0x02000232 RID: 562
	internal sealed class EventValidationStore
	{
		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06001A96 RID: 6806 RVA: 0x000537D3 File Offset: 0x000519D3
		public int Count
		{
			get
			{
				return this._hashes.Count;
			}
		}

		// Token: 0x06001A97 RID: 6807 RVA: 0x000537E0 File Offset: 0x000519E0
		public void Add(string target, string argument)
		{
			this._hashes.Add(EventValidationStore.Hash(target, argument));
		}

		// Token: 0x06001A98 RID: 6808 RVA: 0x000537F8 File Offset: 0x000519F8
		public EventValidationStore Clone()
		{
			EventValidationStore eventValidationStore = new EventValidationStore();
			eventValidationStore._hashes.UnionWith(this._hashes);
			return eventValidationStore;
		}

		// Token: 0x06001A99 RID: 6809 RVA: 0x0005381D File Offset: 0x00051A1D
		public bool Contains(string target, string argument)
		{
			return this._hashes.Contains(EventValidationStore.Hash(target, argument));
		}

		// Token: 0x06001A9A RID: 6810 RVA: 0x00053834 File Offset: 0x00051A34
		private static void CopyStringToBuffer(string s, byte[] buffer, ref int offset)
		{
			int num = (s != null) ? s.Length : 0;
			int num2 = offset;
			offset = num2 + 1;
			buffer[num2] = (byte)(num >> 24);
			num2 = offset;
			offset = num2 + 1;
			buffer[num2] = (byte)(num >> 16);
			num2 = offset;
			offset = num2 + 1;
			buffer[num2] = (byte)(num >> 8);
			num2 = offset;
			offset = num2 + 1;
			buffer[num2] = (byte)num;
			if (s != null)
			{
				foreach (char c in s)
				{
					num2 = offset;
					offset = num2 + 1;
					buffer[num2] = (byte)(c >> 8);
					num2 = offset;
					offset = num2 + 1;
					buffer[num2] = (byte)c;
				}
			}
		}

		// Token: 0x06001A9B RID: 6811 RVA: 0x000538C4 File Offset: 0x00051AC4
		public static EventValidationStore DeserializeFrom(Stream inputStream)
		{
			EventValidationStore.DeserializingBinaryReader deserializingBinaryReader = new EventValidationStore.DeserializingBinaryReader(inputStream);
			byte b = deserializingBinaryReader.ReadByte();
			if (b != 0)
			{
				throw new InvalidOperationException(SR.GetString("InvalidSerializedData"));
			}
			EventValidationStore eventValidationStore = new EventValidationStore();
			int num = deserializingBinaryReader.Read7BitEncodedInt();
			for (int i = 0; i < num; i++)
			{
				byte[] array = deserializingBinaryReader.ReadBytes(16);
				if (array.Length != 16)
				{
					throw new InvalidOperationException(SR.GetString("InvalidSerializedData"));
				}
				eventValidationStore._hashes.Add(array);
			}
			return eventValidationStore;
		}

		// Token: 0x06001A9C RID: 6812 RVA: 0x00053940 File Offset: 0x00051B40
		private static byte[] Hash(string target, string argument)
		{
			int num = (target != null) ? target.Length : 0;
			int num2 = (argument != null) ? argument.Length : 0;
			byte[] buffer = new byte[8 + (num + num2) * 2];
			int num3 = 0;
			EventValidationStore.CopyStringToBuffer(target, buffer, ref num3);
			EventValidationStore.CopyStringToBuffer(argument, buffer, ref num3);
			byte[] src;
			using (SHA256 sha = CryptoAlgorithms.CreateSHA256())
			{
				src = sha.ComputeHash(buffer);
			}
			byte[] array = new byte[16];
			Buffer.BlockCopy(src, 0, array, 0, 16);
			return array;
		}

		// Token: 0x06001A9D RID: 6813 RVA: 0x000539D0 File Offset: 0x00051BD0
		public void SerializeTo(Stream outputStream)
		{
			EventValidationStore.SerializingBinaryWriter serializingBinaryWriter = new EventValidationStore.SerializingBinaryWriter(outputStream);
			serializingBinaryWriter.Write(0);
			serializingBinaryWriter.Write7BitEncodedInt(this._hashes.Count);
			foreach (byte[] buffer in this._hashes)
			{
				serializingBinaryWriter.Write(buffer);
			}
		}

		// Token: 0x04001847 RID: 6215
		private const int HASH_SIZE_IN_BYTES = 16;

		// Token: 0x04001848 RID: 6216
		private readonly HashSet<byte[]> _hashes = new HashSet<byte[]>(EventValidationStore.HashEqualityComparer.Instance);

		// Token: 0x02000952 RID: 2386
		private sealed class HashEqualityComparer : IEqualityComparer<byte[]>
		{
			// Token: 0x060069A7 RID: 27047 RVA: 0x000031C1 File Offset: 0x000013C1
			private HashEqualityComparer()
			{
			}

			// Token: 0x060069A8 RID: 27048 RVA: 0x00177768 File Offset: 0x00175968
			public bool Equals(byte[] x, byte[] y)
			{
				for (int i = 0; i < 16; i++)
				{
					if (x[i] != y[i])
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x060069A9 RID: 27049 RVA: 0x0017778D File Offset: 0x0017598D
			public int GetHashCode(byte[] obj)
			{
				return BitConverter.ToInt32(obj, 0);
			}

			// Token: 0x040037D7 RID: 14295
			internal static readonly EventValidationStore.HashEqualityComparer Instance = new EventValidationStore.HashEqualityComparer();
		}

		// Token: 0x02000953 RID: 2387
		private sealed class DeserializingBinaryReader : BinaryReader
		{
			// Token: 0x060069AB RID: 27051 RVA: 0x001777A2 File Offset: 0x001759A2
			public DeserializingBinaryReader(Stream input) : base(input)
			{
			}

			// Token: 0x060069AC RID: 27052 RVA: 0x00003A85 File Offset: 0x00001C85
			protected override void Dispose(bool disposing)
			{
			}

			// Token: 0x060069AD RID: 27053 RVA: 0x001777AB File Offset: 0x001759AB
			public new int Read7BitEncodedInt()
			{
				return base.Read7BitEncodedInt();
			}
		}

		// Token: 0x02000954 RID: 2388
		private sealed class SerializingBinaryWriter : BinaryWriter
		{
			// Token: 0x060069AE RID: 27054 RVA: 0x001777B3 File Offset: 0x001759B3
			public SerializingBinaryWriter(Stream input) : base(input)
			{
			}

			// Token: 0x060069AF RID: 27055 RVA: 0x00003A85 File Offset: 0x00001C85
			protected override void Dispose(bool disposing)
			{
			}

			// Token: 0x060069B0 RID: 27056 RVA: 0x001777BC File Offset: 0x001759BC
			public new void Write7BitEncodedInt(int value)
			{
				base.Write7BitEncodedInt(value);
			}
		}
	}
}
