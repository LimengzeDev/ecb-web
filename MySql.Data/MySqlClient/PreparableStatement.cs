using System;
using System.Collections;
using System.Text;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000021 RID: 33
	internal class PreparableStatement : Statement
	{
		// Token: 0x0600013B RID: 315 RVA: 0x00008A22 File Offset: 0x00007A22
		public PreparableStatement(MySqlCommand command, string text) : base(command, text)
		{
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00008A2C File Offset: 0x00007A2C
		public int NumParameters
		{
			get
			{
				return this.paramList.Length;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00008A36 File Offset: 0x00007A36
		// (set) Token: 0x0600013E RID: 318 RVA: 0x00008A3E File Offset: 0x00007A3E
		public int ExecutionCount
		{
			get
			{
				return this.executionCount;
			}
			set
			{
				this.executionCount = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00008A47 File Offset: 0x00007A47
		public bool IsPrepared
		{
			get
			{
				return this.statementId > 0;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00008A52 File Offset: 0x00007A52
		public int StatementId
		{
			get
			{
				return this.statementId;
			}
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00008A5C File Offset: 0x00007A5C
		public virtual void Prepare()
		{
			string sql;
			ArrayList arrayList = this.PrepareCommandText(out sql);
			this.statementId = base.Driver.PrepareStatement(sql, ref this.paramList);
			for (int i = 0; i < arrayList.Count; i++)
			{
				this.paramList[i].ColumnName = (string)arrayList[i];
			}
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00008AB4 File Offset: 0x00007AB4
		public override void Execute()
		{
			if (!this.IsPrepared)
			{
				base.Execute();
				return;
			}
			MySqlStream mySqlStream = new MySqlStream(base.Driver.Encoding);
			BitArray bitArray = new BitArray(base.Parameters.Count);
			if (this.paramList != null)
			{
				for (int i = 0; i < this.paramList.Length; i++)
				{
					MySqlParameter mySqlParameter = base.Parameters[this.paramList[i].ColumnName];
					if (mySqlParameter.Value == DBNull.Value || mySqlParameter.Value == null)
					{
						bitArray[i] = true;
					}
				}
			}
			byte[] array = new byte[(base.Parameters.Count + 7) / 8];
			if (array.Length > 0)
			{
				bitArray.CopyTo(array, 0);
			}
			mySqlStream.WriteInteger((long)this.statementId, 4);
			mySqlStream.WriteByte(0);
			mySqlStream.WriteInteger(1L, 4);
			mySqlStream.Write(array);
			mySqlStream.WriteByte(1);
			if (this.paramList != null)
			{
				foreach (MySqlField mySqlField in this.paramList)
				{
					MySqlParameter mySqlParameter2 = base.Parameters[mySqlField.ColumnName];
					mySqlStream.WriteInteger((long)mySqlParameter2.GetPSType(), 2);
				}
				foreach (MySqlField mySqlField2 in this.paramList)
				{
					int num = base.Parameters.IndexOf(mySqlField2.ColumnName);
					if (num == -1)
					{
						throw new MySqlException("Parameter '" + mySqlField2.ColumnName + "' is not defined.");
					}
					MySqlParameter mySqlParameter3 = base.Parameters[num];
					if (mySqlParameter3.Value != DBNull.Value && mySqlParameter3.Value != null)
					{
						mySqlStream.Encoding = mySqlField2.Encoding;
						mySqlParameter3.Serialize(mySqlStream, true);
					}
				}
			}
			this.executionCount++;
			base.Driver.ExecuteStatement(mySqlStream.InternalBuffer.ToArray());
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00008CA0 File Offset: 0x00007CA0
		public override bool ExecuteNext()
		{
			return !this.IsPrepared && base.ExecuteNext();
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00008CB4 File Offset: 0x00007CB4
		private ArrayList PrepareCommandText(out string stripped_sql)
		{
			StringBuilder stringBuilder = new StringBuilder();
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = base.TokenizeSql(this.ResolvedCommandText);
			arrayList.Clear();
			foreach (object obj in arrayList2)
			{
				string text = (string)obj;
				if (text[0] != base.Connection.ParameterMarker)
				{
					stringBuilder.Append(text);
				}
				else
				{
					arrayList.Add(text);
					stringBuilder.Append(base.Connection.ParameterMarker);
				}
			}
			stripped_sql = stringBuilder.ToString();
			return arrayList;
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00008D68 File Offset: 0x00007D68
		public virtual void CloseStatement()
		{
			if (!this.IsPrepared)
			{
				return;
			}
			base.Driver.CloseStatement(this.statementId);
			this.statementId = 0;
		}

		// Token: 0x04000161 RID: 353
		private MySqlField[] paramList;

		// Token: 0x04000162 RID: 354
		private int executionCount;

		// Token: 0x04000163 RID: 355
		private int statementId;
	}
}
