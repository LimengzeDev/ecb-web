using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace System.Data.SqlClient
{
	// Token: 0x020001B4 RID: 436
	internal sealed class SqlCommandSet
	{
		// Token: 0x06001A2B RID: 6699 RVA: 0x000BB524 File Offset: 0x000BA924
		internal SqlCommandSet()
		{
			this._batchCommand = new SqlCommand();
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06001A2C RID: 6700 RVA: 0x000BB560 File Offset: 0x000BA960
		private SqlCommand BatchCommand
		{
			get
			{
				SqlCommand batchCommand = this._batchCommand;
				if (batchCommand == null)
				{
					throw ADP.ObjectDisposed(this);
				}
				return batchCommand;
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06001A2D RID: 6701 RVA: 0x000BB580 File Offset: 0x000BA980
		internal int CommandCount
		{
			get
			{
				return this.CommandList.Count;
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06001A2E RID: 6702 RVA: 0x000BB598 File Offset: 0x000BA998
		private List<SqlCommandSet.LocalCommand> CommandList
		{
			get
			{
				List<SqlCommandSet.LocalCommand> commandList = this._commandList;
				if (commandList == null)
				{
					throw ADP.ObjectDisposed(this);
				}
				return commandList;
			}
		}

		// Token: 0x170003B6 RID: 950
		// (set) Token: 0x06001A2F RID: 6703 RVA: 0x000BB5B8 File Offset: 0x000BA9B8
		internal int CommandTimeout
		{
			set
			{
				this.BatchCommand.CommandTimeout = value;
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06001A30 RID: 6704 RVA: 0x000BB5D4 File Offset: 0x000BA9D4
		// (set) Token: 0x06001A31 RID: 6705 RVA: 0x000BB5EC File Offset: 0x000BA9EC
		internal SqlConnection Connection
		{
			get
			{
				return this.BatchCommand.Connection;
			}
			set
			{
				this.BatchCommand.Connection = value;
			}
		}

		// Token: 0x170003B8 RID: 952
		// (set) Token: 0x06001A32 RID: 6706 RVA: 0x000BB608 File Offset: 0x000BAA08
		internal SqlTransaction Transaction
		{
			set
			{
				this.BatchCommand.Transaction = value;
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06001A33 RID: 6707 RVA: 0x000BB624 File Offset: 0x000BAA24
		internal int ObjectID
		{
			get
			{
				return this._objectID;
			}
		}

		// Token: 0x06001A34 RID: 6708 RVA: 0x000BB638 File Offset: 0x000BAA38
		internal void Append(SqlCommand command)
		{
			ADP.CheckArgumentNull(command, "command");
			Bid.Trace("<sc.SqlCommandSet.Append|API> %d#, command=%d, parameterCount=%d\n", this.ObjectID, command.ObjectID, command.Parameters.Count);
			string commandText = command.CommandText;
			if (ADP.IsEmpty(commandText))
			{
				throw ADP.CommandTextRequired("Append");
			}
			CommandType commandType = command.CommandType;
			if (commandType == CommandType.Text || commandType == CommandType.StoredProcedure)
			{
				SqlParameterCollection sqlParameterCollection = null;
				SqlParameterCollection parameters = command.Parameters;
				if (0 < parameters.Count)
				{
					sqlParameterCollection = new SqlParameterCollection();
					for (int i = 0; i < parameters.Count; i++)
					{
						SqlParameter sqlParameter = new SqlParameter();
						parameters[i].CopyTo(sqlParameter);
						sqlParameterCollection.Add(sqlParameter);
						if (!SqlCommandSet.SqlIdentifierParser.IsMatch(sqlParameter.ParameterName))
						{
							throw ADP.BadParameterName(sqlParameter.ParameterName);
						}
					}
					foreach (object obj in sqlParameterCollection)
					{
						SqlParameter sqlParameter2 = (SqlParameter)obj;
						object value = sqlParameter2.Value;
						byte[] array = value as byte[];
						if (array != null)
						{
							int offset = sqlParameter2.Offset;
							int size = sqlParameter2.Size;
							int num = array.Length - offset;
							if (size != 0 && size < num)
							{
								num = size;
							}
							byte[] array2 = new byte[Math.Max(num, 0)];
							Buffer.BlockCopy(array, offset, array2, 0, array2.Length);
							sqlParameter2.Offset = 0;
							sqlParameter2.Value = array2;
						}
						else
						{
							char[] array3 = value as char[];
							if (array3 != null)
							{
								int offset2 = sqlParameter2.Offset;
								int size2 = sqlParameter2.Size;
								int num2 = array3.Length - offset2;
								if (size2 != 0 && size2 < num2)
								{
									num2 = size2;
								}
								char[] array4 = new char[Math.Max(num2, 0)];
								Buffer.BlockCopy(array3, offset2, array4, 0, array4.Length * 2);
								sqlParameter2.Offset = 0;
								sqlParameter2.Value = array4;
							}
							else
							{
								ICloneable cloneable = value as ICloneable;
								if (cloneable != null)
								{
									sqlParameter2.Value = cloneable.Clone();
								}
							}
						}
					}
				}
				int returnParameterIndex = -1;
				if (sqlParameterCollection != null)
				{
					for (int j = 0; j < sqlParameterCollection.Count; j++)
					{
						if (ParameterDirection.ReturnValue == sqlParameterCollection[j].Direction)
						{
							returnParameterIndex = j;
							break;
						}
					}
				}
				SqlCommandSet.LocalCommand item = new SqlCommandSet.LocalCommand(commandText, sqlParameterCollection, returnParameterIndex, command.CommandType, command.ColumnEncryptionSetting);
				this.CommandList.Add(item);
				return;
			}
			if (commandType == CommandType.TableDirect)
			{
				throw SQL.NotSupportedCommandType(commandType);
			}
			throw ADP.InvalidCommandType(commandType);
		}

		// Token: 0x06001A35 RID: 6709 RVA: 0x000BB8C0 File Offset: 0x000BACC0
		internal static void BuildStoredProcedureName(StringBuilder builder, string part)
		{
			if (part != null && 0 < part.Length)
			{
				if ('[' == part[0])
				{
					int num = 0;
					foreach (char c in part)
					{
						if (']' == c)
						{
							num++;
						}
					}
					if (1 == num % 2)
					{
						builder.Append(part);
						return;
					}
				}
				SqlServerEscapeHelper.EscapeIdentifier(builder, part);
			}
		}

		// Token: 0x06001A36 RID: 6710 RVA: 0x000BB920 File Offset: 0x000BAD20
		internal void Clear()
		{
			Bid.Trace("<sc.SqlCommandSet.Clear|API> %d#\n", this.ObjectID);
			DbCommand batchCommand = this.BatchCommand;
			if (batchCommand != null)
			{
				batchCommand.Parameters.Clear();
				batchCommand.CommandText = null;
			}
			List<SqlCommandSet.LocalCommand> commandList = this._commandList;
			if (commandList != null)
			{
				commandList.Clear();
			}
		}

		// Token: 0x06001A37 RID: 6711 RVA: 0x000BB96C File Offset: 0x000BAD6C
		internal void Dispose()
		{
			Bid.Trace("<sc.SqlCommandSet.Dispose|API> %d#\n", this.ObjectID);
			SqlCommand batchCommand = this._batchCommand;
			this._commandList = null;
			this._batchCommand = null;
			if (batchCommand != null)
			{
				batchCommand.Dispose();
			}
		}

		// Token: 0x06001A38 RID: 6712 RVA: 0x000BB9A8 File Offset: 0x000BADA8
		internal int ExecuteNonQuery()
		{
			SqlConnection.ExecutePermission.Demand();
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<sc.SqlCommandSet.ExecuteNonQuery|API> %d#", this.ObjectID);
			int result;
			try
			{
				if (this.Connection.IsContextConnection)
				{
					throw SQL.BatchedUpdatesNotAvailableOnContextConnection();
				}
				this.ValidateCommandBehavior("ExecuteNonQuery", CommandBehavior.Default);
				this.BatchCommand.BatchRPCMode = true;
				this.BatchCommand.ClearBatchCommand();
				this.BatchCommand.Parameters.Clear();
				for (int i = 0; i < this._commandList.Count; i++)
				{
					SqlCommandSet.LocalCommand localCommand = this._commandList[i];
					this.BatchCommand.AddBatchCommand(localCommand.CommandText, localCommand.Parameters, localCommand.CmdType, localCommand.ColumnEncryptionSetting);
				}
				result = this.BatchCommand.ExecuteBatchRPCCommand();
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
			return result;
		}

		// Token: 0x06001A39 RID: 6713 RVA: 0x000BBA90 File Offset: 0x000BAE90
		internal SqlParameter GetParameter(int commandIndex, int parameterIndex)
		{
			return this.CommandList[commandIndex].Parameters[parameterIndex];
		}

		// Token: 0x06001A3A RID: 6714 RVA: 0x000BBAB4 File Offset: 0x000BAEB4
		internal bool GetBatchedAffected(int commandIdentifier, out int recordsAffected, out Exception error)
		{
			error = this.BatchCommand.GetErrors(commandIdentifier);
			int? recordsAffected2 = this.BatchCommand.GetRecordsAffected(commandIdentifier);
			recordsAffected = recordsAffected2.GetValueOrDefault();
			return recordsAffected2 != null;
		}

		// Token: 0x06001A3B RID: 6715 RVA: 0x000BBAEC File Offset: 0x000BAEEC
		internal int GetParameterCount(int commandIndex)
		{
			return this.CommandList[commandIndex].Parameters.Count;
		}

		// Token: 0x06001A3C RID: 6716 RVA: 0x000BBB10 File Offset: 0x000BAF10
		private void ValidateCommandBehavior(string method, CommandBehavior behavior)
		{
			if ((behavior & ~(CommandBehavior.SequentialAccess | CommandBehavior.CloseConnection)) != CommandBehavior.Default)
			{
				ADP.ValidateCommandBehavior(behavior);
				throw ADP.NotSupportedCommandBehavior(behavior & ~(CommandBehavior.SequentialAccess | CommandBehavior.CloseConnection), method);
			}
		}

		// Token: 0x04000F3D RID: 3901
		private const string SqlIdentifierPattern = "^@[\\p{Lo}\\p{Lu}\\p{Ll}\\p{Lm}_@#][\\p{Lo}\\p{Lu}\\p{Ll}\\p{Lm}\\p{Nd}＿_@#\\$]*$";

		// Token: 0x04000F3E RID: 3902
		private static readonly Regex SqlIdentifierParser = new Regex("^@[\\p{Lo}\\p{Lu}\\p{Ll}\\p{Lm}_@#][\\p{Lo}\\p{Lu}\\p{Ll}\\p{Lm}\\p{Nd}＿_@#\\$]*$", RegexOptions.ExplicitCapture | RegexOptions.Singleline);

		// Token: 0x04000F3F RID: 3903
		private List<SqlCommandSet.LocalCommand> _commandList = new List<SqlCommandSet.LocalCommand>();

		// Token: 0x04000F40 RID: 3904
		private SqlCommand _batchCommand;

		// Token: 0x04000F41 RID: 3905
		private static int _objectTypeCount;

		// Token: 0x04000F42 RID: 3906
		internal readonly int _objectID = Interlocked.Increment(ref SqlCommandSet._objectTypeCount);

		// Token: 0x020003A6 RID: 934
		private sealed class LocalCommand
		{
			// Token: 0x060034D3 RID: 13523 RVA: 0x001439E0 File Offset: 0x00142DE0
			internal LocalCommand(string commandText, SqlParameterCollection parameters, int returnParameterIndex, CommandType cmdType, SqlCommandColumnEncryptionSetting columnEncryptionSetting)
			{
				this.CommandText = commandText;
				this.Parameters = parameters;
				this.ReturnParameterIndex = returnParameterIndex;
				this.CmdType = cmdType;
				this.ColumnEncryptionSetting = columnEncryptionSetting;
			}

			// Token: 0x04002007 RID: 8199
			internal readonly string CommandText;

			// Token: 0x04002008 RID: 8200
			internal readonly SqlParameterCollection Parameters;

			// Token: 0x04002009 RID: 8201
			internal readonly int ReturnParameterIndex;

			// Token: 0x0400200A RID: 8202
			internal readonly CommandType CmdType;

			// Token: 0x0400200B RID: 8203
			internal readonly SqlCommandColumnEncryptionSetting ColumnEncryptionSetting;
		}
	}
}
