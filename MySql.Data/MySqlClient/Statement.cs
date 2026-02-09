using System;
using System.Collections;
using System.IO;
using System.Text;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000020 RID: 32
	internal abstract class Statement
	{
		// Token: 0x0600012D RID: 301 RVA: 0x000085F3 File Offset: 0x000075F3
		private Statement(MySqlCommand cmd)
		{
			this.command = cmd;
			this.buffers = new ArrayList();
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0000860D File Offset: 0x0000760D
		public Statement(MySqlCommand cmd, string text) : this(cmd)
		{
			this.commandText = text;
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600012F RID: 303 RVA: 0x0000861D File Offset: 0x0000761D
		public virtual string ResolvedCommandText
		{
			get
			{
				return this.commandText;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00008625 File Offset: 0x00007625
		protected Driver Driver
		{
			get
			{
				return this.command.Connection.driver;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00008637 File Offset: 0x00007637
		protected MySqlConnection Connection
		{
			get
			{
				return this.command.Connection;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00008644 File Offset: 0x00007644
		protected MySqlParameterCollection Parameters
		{
			get
			{
				return this.command.Parameters;
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00008651 File Offset: 0x00007651
		public virtual void Close()
		{
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00008653 File Offset: 0x00007653
		public virtual void Resolve()
		{
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00008655 File Offset: 0x00007655
		public virtual void Execute()
		{
			this.BindParameters();
			this.ExecuteNext();
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00008664 File Offset: 0x00007664
		public virtual bool ExecuteNext()
		{
			if (this.buffers.Count == 0)
			{
				return false;
			}
			MemoryStream memoryStream = (MemoryStream)this.buffers[0];
			this.Driver.Query(memoryStream.GetBuffer(), (int)memoryStream.Length);
			this.buffers.RemoveAt(0);
			return true;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x000086B8 File Offset: 0x000076B8
		protected virtual void BindParameters()
		{
			ArrayList arrayList = this.TokenizeSql(this.ResolvedCommandText);
			MySqlStream mySqlStream = new MySqlStream(this.Driver.Encoding);
			mySqlStream.Version = this.Driver.Version;
			string a = (string)arrayList[arrayList.Count - 1];
			if (a != ";")
			{
				arrayList.Add(";");
			}
			foreach (object obj in arrayList)
			{
				string text = (string)obj;
				if (text.Trim().Length != 0)
				{
					if (text == ";")
					{
						this.buffers.Add(mySqlStream.InternalBuffer);
						mySqlStream = new MySqlStream(this.Driver.Encoding);
					}
					else if (text[0] != this.Parameters.ParameterMarker || !this.SerializeParameter(this.Parameters, mySqlStream, text))
					{
						mySqlStream.WriteStringNoNull(text);
					}
				}
			}
		}

		// Token: 0x06000138 RID: 312 RVA: 0x000087D4 File Offset: 0x000077D4
		private MySqlParameter GetParameter(MySqlParameterCollection parameters, string name)
		{
			int num = parameters.IndexOf(name);
			if (num == -1)
			{
				name = name.Substring(1);
				num = this.Parameters.IndexOf(name);
				if (num == -1)
				{
					return null;
				}
			}
			return parameters[num];
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00008810 File Offset: 0x00007810
		private bool SerializeParameter(MySqlParameterCollection parameters, MySqlStream stream, string parmName)
		{
			MySqlParameter parameter = this.GetParameter(parameters, parmName);
			if (parameter != null)
			{
				parameter.Serialize(stream, false);
				return true;
			}
			if (this.Connection.Settings.UseOldSyntax)
			{
				return false;
			}
			throw new MySqlException(string.Format(Resources.ParameterMustBeDefined, parmName));
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00008858 File Offset: 0x00007858
		public ArrayList TokenizeSql(string sql)
		{
			bool flag = this.Connection.Settings.AllowBatch & this.Driver.SupportsBatch;
			char c = '\0';
			char parameterMarker = this.Connection.ParameterMarker;
			StringBuilder stringBuilder = new StringBuilder();
			bool flag2 = false;
			ArrayList arrayList = new ArrayList();
			sql = sql.TrimStart(new char[]
			{
				';'
			}).TrimEnd(new char[]
			{
				';'
			});
			int i = 0;
			while (i < sql.Length)
			{
				char c2 = sql[i];
				if (flag2)
				{
					flag2 = !flag2;
					goto IL_191;
				}
				if (c2 == c)
				{
					c = '\0';
					goto IL_191;
				}
				if (c2 == ';' && !flag2 && c == '\0' && !flag)
				{
					arrayList.Add(stringBuilder.ToString());
					arrayList.Add(";");
					stringBuilder.Remove(0, stringBuilder.Length);
				}
				else
				{
					if ((c2 == '\'' || c2 == '"' || c2 == '`') && !flag2 && c == '\0')
					{
						c = c2;
						goto IL_191;
					}
					if (c2 == '\\')
					{
						flag2 = !flag2;
						goto IL_191;
					}
					if (c2 == parameterMarker && c == '\0' && !flag2)
					{
						arrayList.Add(stringBuilder.ToString());
						stringBuilder.Remove(0, stringBuilder.Length);
						goto IL_191;
					}
					if (stringBuilder.Length > 0 && stringBuilder[0] == parameterMarker && !char.IsLetterOrDigit(c2) && c2 != '_' && c2 != '.' && c2 != '$' && c2 != '@' && c2 != parameterMarker && c2 != '?' && c2 != parameterMarker)
					{
						arrayList.Add(stringBuilder.ToString());
						stringBuilder.Remove(0, stringBuilder.Length);
						goto IL_191;
					}
					goto IL_191;
				}
				IL_19A:
				i++;
				continue;
				IL_191:
				stringBuilder.Append(c2);
				goto IL_19A;
			}
			arrayList.Add(stringBuilder.ToString());
			return arrayList;
		}

		// Token: 0x0400015E RID: 350
		protected MySqlCommand command;

		// Token: 0x0400015F RID: 351
		protected string commandText;

		// Token: 0x04000160 RID: 352
		private ArrayList buffers;
	}
}
