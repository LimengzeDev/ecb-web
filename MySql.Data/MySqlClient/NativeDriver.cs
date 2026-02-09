using System;
using System.Collections;
using System.IO;
using System.Net.Security;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using MySql.Data.Common;
using MySql.Data.Types;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200000A RID: 10
	internal class NativeDriver : Driver
	{
		// Token: 0x06000068 RID: 104 RVA: 0x00003803 File Offset: 0x00002803
		public NativeDriver(MySqlConnectionStringBuilder settings) : base(settings)
		{
			this.isOpen = false;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003814 File Offset: 0x00002814
		~NativeDriver()
		{
			this.Close();
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00003840 File Offset: 0x00002840
		public ClientFlags Flags
		{
			get
			{
				return this.connectionFlags;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00003848 File Offset: 0x00002848
		public override bool SupportsBatch
		{
			get
			{
				if ((this.Flags & ClientFlags.MULTI_STATEMENTS) != (ClientFlags)0)
				{
					if (this.version.isAtLeast(4, 1, 0) && !this.version.isAtLeast(4, 1, 10))
					{
						object obj = this.serverProps["query_cache_type"];
						object obj2 = this.serverProps["query_cache_size"];
						if (obj != null && obj.Equals("ON") && obj2 != null && !obj2.Equals("0"))
						{
							return false;
						}
					}
					return true;
				}
				return false;
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x000038CC File Offset: 0x000028CC
		private void ExecuteCommand(DBCmd cmd, byte[] bytes, int length)
		{
			try
			{
				this.stream.StartOutput((ulong)((long)length + 1L), true);
				this.stream.WriteByte((byte)cmd);
				if (length > 0)
				{
					this.stream.Write(bytes, 0, length);
				}
				this.stream.Flush();
			}
			catch (MySqlException ex)
			{
				if (ex.IsFatal)
				{
					this.isOpen = false;
					this.Close();
				}
				throw;
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003940 File Offset: 0x00002940
		private void ReadOk(bool read)
		{
			try
			{
				if (read)
				{
					this.stream.OpenPacket();
				}
				byte b = (byte)this.stream.ReadByte();
				if (b != 0)
				{
					throw new MySqlException("Out of sync with server", true, null);
				}
				this.stream.ReadFieldLength();
				this.stream.ReadFieldLength();
				if (this.stream.HasMoreData)
				{
					this.serverStatus = (ServerStatusFlags)this.stream.ReadInteger(2);
					this.stream.ReadInteger(2);
					if (this.stream.HasMoreData)
					{
						this.stream.ReadLenString();
					}
				}
			}
			catch (MySqlException ex)
			{
				if (ex.IsFatal)
				{
					this.isOpen = false;
					this.Close();
				}
				throw;
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003A00 File Offset: 0x00002A00
		public override void SetDatabase(string dbName)
		{
			byte[] bytes = base.Encoding.GetBytes(dbName);
			this.ExecuteCommand(DBCmd.INIT_DB, bytes, bytes.Length);
			this.ReadOk(true);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003A2C File Offset: 0x00002A2C
		public override void Configure(MySqlConnection conn)
		{
			base.Configure(conn);
			this.stream.MaxPacketSize = (ulong)this.maxPacketSize;
			this.stream.Encoding = base.Encoding;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003A58 File Offset: 0x00002A58
		public override void Open()
		{
			base.Open();
			try
			{
				if (base.Settings.ConnectionProtocol == MySqlConnectionProtocol.SharedMemory)
				{
					SharedMemoryStream sharedMemoryStream = new SharedMemoryStream(base.Settings.SharedMemoryName);
					sharedMemoryStream.Open(base.Settings.ConnectionTimeout);
					this.baseStream = sharedMemoryStream;
				}
				else
				{
					string pipeName = base.Settings.PipeName;
					if (base.Settings.ConnectionProtocol != MySqlConnectionProtocol.NamedPipe)
					{
						pipeName = null;
					}
					StreamCreator streamCreator = new StreamCreator(base.Settings.Server, base.Settings.Port, pipeName);
					this.baseStream = streamCreator.GetStream(base.Settings.ConnectionTimeout);
				}
				if (this.baseStream == null)
				{
					throw new Exception();
				}
			}
			catch (Exception inner)
			{
				throw new MySqlException(Resources.UnableToConnectToHost, 1042, inner);
			}
			if (this.baseStream == null)
			{
				throw new MySqlException("Unable to connect to any of the specified MySQL hosts");
			}
			int num = 16581375;
			this.stream = new MySqlStream(this.baseStream, this.encoding, false);
			this.stream.OpenPacket();
			this.protocol = this.stream.ReadByte();
			string versionString = this.stream.ReadString();
			this.version = DBVersion.Parse(versionString);
			this.threadId = this.stream.ReadInteger(4);
			this.encryptionSeed = this.stream.ReadString();
			if (this.version.isAtLeast(4, 0, 8))
			{
				num = 16777215;
			}
			this.serverCaps = (ClientFlags)0;
			if (this.stream.HasMoreData)
			{
				this.serverCaps = (ClientFlags)this.stream.ReadInteger(2);
			}
			if (this.version.isAtLeast(4, 1, 1))
			{
				this.serverCharSetIndex = this.stream.ReadInteger(1);
				this.serverStatus = (ServerStatusFlags)this.stream.ReadInteger(2);
				this.stream.SkipBytes(13);
				string str = this.stream.ReadString();
				this.encryptionSeed += str;
			}
			this.SetConnectionFlags();
			this.stream.StartOutput(0UL, false);
			this.stream.WriteInteger((long)this.connectionFlags, this.version.isAtLeast(4, 1, 0) ? 4 : 2);
			if (this.connectionString.UseSSL && (this.serverCaps & ClientFlags.SSL) != (ClientFlags)0)
			{
				this.stream.Flush();
				this.StartSSL();
				this.stream.StartOutput(0UL, false);
				this.stream.WriteInteger((long)this.connectionFlags, this.version.isAtLeast(4, 1, 0) ? 4 : 2);
			}
			this.stream.WriteInteger((long)num, this.version.isAtLeast(4, 1, 0) ? 4 : 3);
			if (this.version.isAtLeast(4, 1, 1))
			{
				this.stream.WriteByte(8);
				this.stream.Write(new byte[23]);
			}
			this.Authenticate();
			if ((this.connectionFlags & ClientFlags.COMPRESS) != (ClientFlags)0)
			{
				this.stream = new MySqlStream(this.baseStream, this.encoding, true);
			}
			this.stream.Version = this.version;
			this.stream.MaxBlockSize = num;
			this.isOpen = true;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00003D88 File Offset: 0x00002D88
		private void StartSSL()
		{
			RemoteCertificateValidationCallback userCertificateValidationCallback = new RemoteCertificateValidationCallback(NativeDriver.NoServerCheckValidation);
			SslStream sslStream = new SslStream(this.baseStream, true, userCertificateValidationCallback, null);
			try
			{
				X509CertificateCollection clientCertificates = new X509CertificateCollection();
				sslStream.AuthenticateAsClient(string.Empty, clientCertificates, SslProtocols.Default, false);
				this.baseStream = sslStream;
				this.stream = new MySqlStream(sslStream, this.encoding, false);
				this.stream.SequenceByte = 2;
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00003E04 File Offset: 0x00002E04
		private static bool NoServerCheckValidation(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			return true;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00003E08 File Offset: 0x00002E08
		private void SetConnectionFlags()
		{
			ClientFlags clientFlags = ClientFlags.FOUND_ROWS;
			if (this.version.isAtLeast(4, 1, 1))
			{
				clientFlags |= ClientFlags.PROTOCOL_41;
				clientFlags |= ClientFlags.TRANSACTIONS;
				if (this.connectionString.AllowBatch)
				{
					clientFlags |= ClientFlags.MULTI_STATEMENTS;
				}
				clientFlags |= ClientFlags.MULTI_RESULTS;
			}
			else if (this.version.isAtLeast(4, 1, 0))
			{
				clientFlags |= ClientFlags.RESERVED;
			}
			if ((this.serverCaps & ClientFlags.LONG_FLAG) != (ClientFlags)0)
			{
				clientFlags |= ClientFlags.LONG_FLAG;
			}
			if ((this.serverCaps & ClientFlags.COMPRESS) != (ClientFlags)0 && this.connectionString.UseCompression)
			{
				clientFlags |= ClientFlags.COMPRESS;
			}
			if (this.protocol > 9)
			{
				clientFlags |= ClientFlags.LONG_PASSWORD;
			}
			else
			{
				clientFlags &= ~ClientFlags.LONG_PASSWORD;
			}
			clientFlags |= ClientFlags.LOCAL_FILES;
			if ((this.serverCaps & ClientFlags.CONNECT_WITH_DB) != (ClientFlags)0 && this.connectionString.Database != null && this.connectionString.Database.Length > 0)
			{
				clientFlags |= ClientFlags.CONNECT_WITH_DB;
			}
			if ((this.serverCaps & ClientFlags.SECURE_CONNECTION) != (ClientFlags)0)
			{
				clientFlags |= ClientFlags.SECURE_CONNECTION;
			}
			if ((this.serverCaps & ClientFlags.SSL) != (ClientFlags)0 && this.connectionString.UseSSL)
			{
				clientFlags |= ClientFlags.SSL;
			}
			this.connectionFlags = clientFlags;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003F24 File Offset: 0x00002F24
		private void Authenticate411()
		{
			if ((this.connectionFlags & ClientFlags.SECURE_CONNECTION) == (ClientFlags)0)
			{
				this.AuthenticateOld();
			}
			this.stream.Write(Crypt.Get411Password(this.connectionString.Password, this.encryptionSeed));
			if ((this.connectionFlags & ClientFlags.CONNECT_WITH_DB) != (ClientFlags)0 && this.connectionString.Database != null)
			{
				this.stream.WriteString(this.connectionString.Database);
			}
			this.stream.Flush();
			this.stream.OpenPacket();
			if (this.stream.IsLastPacket)
			{
				this.stream.StartOutput(0UL, false);
				this.stream.WriteString(Crypt.EncryptPassword(this.connectionString.Password, this.encryptionSeed.Substring(0, 8), true));
				this.stream.Flush();
				this.ReadOk(true);
				return;
			}
			this.ReadOk(false);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00004008 File Offset: 0x00003008
		private void AuthenticateOld()
		{
			this.stream.WriteString(Crypt.EncryptPassword(this.connectionString.Password, this.encryptionSeed, this.protocol > 9));
			if ((this.connectionFlags & ClientFlags.CONNECT_WITH_DB) != (ClientFlags)0 && this.connectionString.Database != null)
			{
				this.stream.WriteString(this.connectionString.Database);
			}
			this.stream.Flush();
			this.ReadOk(true);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000407F File Offset: 0x0000307F
		public void Authenticate()
		{
			this.stream.WriteString(this.connectionString.UserID);
			if (this.version.isAtLeast(4, 1, 1))
			{
				this.Authenticate411();
				return;
			}
			this.AuthenticateOld();
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000040B4 File Offset: 0x000030B4
		public override void Reset()
		{
			this.stream.StartOutput(0UL, true);
			this.stream.WriteByte(17);
			this.Authenticate();
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000040D7 File Offset: 0x000030D7
		public override void Query(byte[] bytes, int length)
		{
			if (base.Settings.Logging)
			{
				Logger.LogCommand(DBCmd.QUERY, this.encoding.GetString(bytes, 0, length));
			}
			this.ExecuteCommand(DBCmd.QUERY, bytes, length);
			this.serverStatus |= ServerStatusFlags.AnotherQuery;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00004114 File Offset: 0x00003114
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				try
				{
					if (this.isOpen)
					{
						this.ExecuteCommand(DBCmd.QUIT, null, 0);
					}
					if (this.stream != null)
					{
						this.stream.Close();
					}
					this.stream = null;
				}
				catch (Exception)
				{
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000416C File Offset: 0x0000316C
		public override bool Ping()
		{
			bool result;
			try
			{
				this.ExecuteCommand(DBCmd.PING, null, 0);
				this.ReadOk(true);
				result = true;
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000041A4 File Offset: 0x000031A4
		public override long ReadResult(ref ulong affectedRows, ref long lastInsertId)
		{
			if ((this.serverStatus & (ServerStatusFlags.MoreResults | ServerStatusFlags.AnotherQuery)) == (ServerStatusFlags)0)
			{
				return -1L;
			}
			lastInsertId = -1L;
			this.stream.OpenPacket();
			long num = this.stream.ReadFieldLength();
			if (num > 0L)
			{
				return num;
			}
			if (-1L == num)
			{
				string filename = this.stream.ReadString();
				this.SendFileToServer(filename);
				return this.ReadResult(ref affectedRows, ref lastInsertId);
			}
			this.serverStatus &= ~(ServerStatusFlags.MoreResults | ServerStatusFlags.AnotherQuery);
			affectedRows = (ulong)this.stream.ReadFieldLength();
			lastInsertId = this.stream.ReadFieldLength();
			if (this.version.isAtLeast(4, 1, 0))
			{
				this.serverStatus = (ServerStatusFlags)this.stream.ReadInteger(2);
				this.warningCount = this.stream.ReadInteger(2);
				if (this.stream.HasMoreData)
				{
					this.stream.ReadLenString();
				}
			}
			return num;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000427C File Offset: 0x0000327C
		private void SendFileToServer(string filename)
		{
			byte[] buffer = new byte[8196];
			FileStream fileStream = null;
			try
			{
				fileStream = new FileStream(filename, FileMode.Open);
				int num2;
				for (long num = fileStream.Length; num > 0L; num -= (long)num2)
				{
					num2 = fileStream.Read(buffer, 4, (int)((num > 8192L) ? 8192L : num));
					this.stream.SendEntirePacketDirectly(buffer, num2);
				}
				this.stream.SendEntirePacketDirectly(buffer, 0);
			}
			catch (Exception ex)
			{
				throw new MySqlException("Error during LOAD DATA LOCAL INFILE", ex);
			}
			finally
			{
				fileStream.Close();
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00004320 File Offset: 0x00003320
		public override bool SkipDataRow()
		{
			bool flag = true;
			if (!this.stream.HasMoreData)
			{
				flag = this.FetchDataRow(-1, 0, 0);
			}
			if (flag)
			{
				this.stream.SkipPacket();
			}
			return flag;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00004358 File Offset: 0x00003358
		private void ReadNullMap(int fieldCount)
		{
			this.nullMap = null;
			byte[] array = new byte[(fieldCount + 9) / 8];
			this.stream.ReadByte();
			this.stream.Read(array, 0, array.Length);
			this.nullMap = new BitArray(array);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x000043A4 File Offset: 0x000033A4
		public override IMySqlValue ReadColumnValue(int index, MySqlField field, IMySqlValue valObject)
		{
			long num = -1L;
			bool isNull;
			if (this.nullMap != null)
			{
				isNull = this.nullMap[index + 2];
			}
			else
			{
				num = this.stream.ReadFieldLength();
				isNull = (num == -1L);
			}
			this.stream.Encoding = field.Encoding;
			return valObject.ReadValue(this.stream, num, isNull);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00004400 File Offset: 0x00003400
		public override void SkipColumnValue(IMySqlValue valObject)
		{
			long num = -1L;
			if (this.nullMap == null)
			{
				num = this.stream.ReadFieldLength();
				if (num == -1L)
				{
					return;
				}
			}
			if (num > -1L)
			{
				this.stream.SkipBytes((int)num);
				return;
			}
			valObject.SkipValue(this.stream);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000444C File Offset: 0x0000344C
		public override MySqlField[] ReadColumnMetadata(int count)
		{
			MySqlField[] array = new MySqlField[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = this.GetFieldMetaData();
			}
			this.ReadEOF();
			return array;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000447C File Offset: 0x0000347C
		private MySqlField GetFieldMetaData()
		{
			MySqlField mySqlField;
			if (this.version.isAtLeast(4, 1, 0))
			{
				mySqlField = this.GetFieldMetaData41();
			}
			else
			{
				this.stream.OpenPacket();
				mySqlField = new MySqlField(this.connection);
				mySqlField.Encoding = this.encoding;
				mySqlField.TableName = this.stream.ReadLenString();
				mySqlField.ColumnName = this.stream.ReadLenString();
				mySqlField.ColumnLength = this.stream.ReadNBytes();
				MySqlDbType type = (MySqlDbType)this.stream.ReadNBytes();
				this.stream.ReadByte();
				ColumnFlags flags;
				if ((this.Flags & ClientFlags.LONG_FLAG) != (ClientFlags)0)
				{
					flags = (ColumnFlags)this.stream.ReadInteger(2);
				}
				else
				{
					flags = (ColumnFlags)this.stream.ReadByte();
				}
				mySqlField.SetTypeAndFlags(type, flags);
				mySqlField.Scale = (byte)this.stream.ReadByte();
				if (!this.version.isAtLeast(3, 23, 15) && this.version.isAtLeast(3, 23, 0))
				{
					MySqlField mySqlField2 = mySqlField;
					mySqlField2.Scale += 1;
				}
			}
			return mySqlField;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00004588 File Offset: 0x00003588
		private MySqlField GetFieldMetaData41()
		{
			MySqlField mySqlField = new MySqlField(this.connection);
			this.stream.OpenPacket();
			mySqlField.Encoding = this.encoding;
			mySqlField.CatalogName = this.stream.ReadLenString();
			mySqlField.DatabaseName = this.stream.ReadLenString();
			mySqlField.TableName = this.stream.ReadLenString();
			mySqlField.RealTableName = this.stream.ReadLenString();
			mySqlField.ColumnName = this.stream.ReadLenString();
			mySqlField.OriginalColumnName = this.stream.ReadLenString();
			this.stream.ReadByte();
			mySqlField.CharacterSetIndex = this.stream.ReadInteger(2);
			mySqlField.ColumnLength = this.stream.ReadInteger(4);
			MySqlDbType type = (MySqlDbType)this.stream.ReadByte();
			ColumnFlags flags;
			if ((this.Flags & ClientFlags.LONG_FLAG) != (ClientFlags)0)
			{
				flags = (ColumnFlags)this.stream.ReadInteger(2);
			}
			else
			{
				flags = (ColumnFlags)this.stream.ReadByte();
			}
			mySqlField.SetTypeAndFlags(type, flags);
			mySqlField.Scale = (byte)this.stream.ReadByte();
			if (this.stream.HasMoreData)
			{
				this.stream.ReadInteger(2);
			}
			if (this.charSets != null && mySqlField.CharacterSetIndex != -1)
			{
				CharacterSet chararcterSet = CharSetMap.GetChararcterSet(base.Version, (string)this.charSets[mySqlField.CharacterSetIndex]);
				mySqlField.MaxLength = chararcterSet.byteCount;
				mySqlField.Encoding = CharSetMap.GetEncoding(this.version, (string)this.charSets[mySqlField.CharacterSetIndex]);
			}
			return mySqlField;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00004724 File Offset: 0x00003724
		public override void ExecuteStatement(byte[] bytes)
		{
			this.ExecuteCommand(DBCmd.EXECUTE, bytes, bytes.Length);
			this.serverStatus |= ServerStatusFlags.AnotherQuery;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00004740 File Offset: 0x00003740
		private void CheckEOF()
		{
			if (!this.stream.IsLastPacket)
			{
				throw new MySqlException("Expected end of data packet");
			}
			this.stream.ReadByte();
			if (this.version.isAtLeast(3, 0, 0) && !this.version.isAtLeast(4, 1, 0))
			{
				this.serverStatus = (ServerStatusFlags)0;
			}
			if (this.stream.HasMoreData && this.version.isAtLeast(4, 1, 0))
			{
				this.warningCount = this.stream.ReadInteger(2);
				this.serverStatus = (ServerStatusFlags)this.stream.ReadInteger(2);
			}
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000047D9 File Offset: 0x000037D9
		private void ReadEOF()
		{
			this.stream.OpenPacket();
			this.CheckEOF();
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000047EC File Offset: 0x000037EC
		public override int PrepareStatement(string sql, ref MySqlField[] parameters)
		{
			byte[] bytes = this.encoding.GetBytes(sql);
			this.ExecuteCommand(DBCmd.PREPARE, bytes, bytes.Length);
			this.stream.OpenPacket();
			int num = this.stream.ReadByte();
			if (num != 0)
			{
				throw new MySqlException("Expected prepared statement marker");
			}
			int result = this.stream.ReadInteger(4);
			int num2 = this.stream.ReadInteger(2);
			int num3 = this.stream.ReadInteger(2);
			this.stream.ReadInteger(3);
			if (num3 > 0)
			{
				parameters = this.ReadColumnMetadata(num3);
				for (int i = 0; i < parameters.Length; i++)
				{
					parameters[i].Encoding = this.encoding;
				}
			}
			if (num2 > 0)
			{
				while (num2-- > 0)
				{
					this.stream.OpenPacket();
					this.stream.SkipPacket();
				}
				this.ReadEOF();
			}
			return result;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000048C9 File Offset: 0x000038C9
		public override bool FetchDataRow(int statementId, int pageSize, int columns)
		{
			this.stream.OpenPacket();
			if (this.stream.IsLastPacket)
			{
				this.CheckEOF();
				return false;
			}
			this.nullMap = null;
			if (statementId > 0)
			{
				this.ReadNullMap(columns);
			}
			return true;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x000048FE File Offset: 0x000038FE
		public override void CloseStatement(int id)
		{
			this.stream.StartOutput(5UL, true);
			this.stream.WriteByte(25);
			this.stream.WriteInteger((long)id, 4);
			this.stream.Flush();
		}

		// Token: 0x0400004C RID: 76
		protected int protocol;

		// Token: 0x0400004D RID: 77
		protected string encryptionSeed;

		// Token: 0x0400004E RID: 78
		protected ClientFlags connectionFlags;

		// Token: 0x0400004F RID: 79
		protected MySqlStream stream;

		// Token: 0x04000050 RID: 80
		protected Stream baseStream;

		// Token: 0x04000051 RID: 81
		private BitArray nullMap;

		// Token: 0x04000052 RID: 82
		private int warningCount;
	}
}
