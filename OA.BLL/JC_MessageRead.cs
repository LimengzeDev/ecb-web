using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Common;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000032 RID: 50
	public class JC_MessageRead
	{
		// Token: 0x06000294 RID: 660 RVA: 0x0002F688 File Offset: 0x0002D888
		public JC_MessageRead()
		{
			string connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
			this._YunEduConnection[0] = connectionString;
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0002F6C8 File Offset: 0x0002D8C8
		public bool Exists(Guid MessageId, Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MessageId;
			array[1].Value = UserId;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_MessageRead_Exists", array, out num2, this._YunEduConnection);
			return num == 1;
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0002F738 File Offset: 0x0002D938
		public bool Add(JC_MessageRead model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsRead", SqlDbType.Bit, 1),
				new SqlParameter("@ReadTime", SqlDbType.DateTime),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.MessageId;
			array[1].Value = model.UserId;
			array[2].Value = model.IsRead;
			array[3].Value = model.ReadTime;
			if (model.RoleId == Guid.Empty)
			{
				array[4].Value = DBNull.Value;
			}
			else
			{
				array[4].Value = model.RoleId;
			}
			array[5].Value = model.ColumnID;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_MessageRead_ADD", array, out num, this._YunEduConnection);
			return num > 0;
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0002F89C File Offset: 0x0002DA9C
		public bool Update(JC_MessageRead model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsRead", SqlDbType.Bit, 1),
				new SqlParameter("@ReadTime", SqlDbType.DateTime),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.MessageId;
			array[1].Value = model.UserId;
			array[2].Value = model.IsRead;
			array[3].Value = model.ReadTime;
			if (model.RoleId == Guid.Empty)
			{
				array[4].Value = DBNull.Value;
			}
			else
			{
				array[4].Value = model.RoleId;
			}
			array[5].Value = model.ColumnID;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_MessageRead_Update", array, out num, this._YunEduConnection);
			return num > 0;
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0002FA00 File Offset: 0x0002DC00
		public bool Delete(Guid MessageId, Guid UserId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MessageId;
			array[1].Value = UserId;
			DbHelperSQL.RunProcedure("UP_JC_MessageRead_Delete", array, out num, this._YunEduConnection);
			return num > 0;
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0002FA74 File Offset: 0x0002DC74
		public JC_MessageRead GetModel(Guid MessageId, Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MessageId;
			array[1].Value = UserId;
			new JC_MessageRead();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_MessageRead_GetModel", array, "ds", this._YunEduConnection);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0002FB20 File Offset: 0x0002DD20
		public JC_MessageRead DataRowToModel(DataRow row)
		{
			JC_MessageRead jc_MessageRead = new JC_MessageRead();
			if (row != null)
			{
				if (row["MessageId"] != null && row["MessageId"].ToString() != "")
				{
					jc_MessageRead.MessageId = new Guid(row["MessageId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					jc_MessageRead.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["IsRead"] != null && row["IsRead"].ToString() != "")
				{
					if (row["IsRead"].ToString() == "1" || row["IsRead"].ToString().ToLower() == "true")
					{
						jc_MessageRead.IsRead = true;
					}
					else
					{
						jc_MessageRead.IsRead = false;
					}
				}
				if (row["ReadTime"] != null && row["ReadTime"].ToString() != "")
				{
					jc_MessageRead.ReadTime = new DateTime?(DateTime.Parse(row["ReadTime"].ToString()));
				}
				if (row["RoleId"] != null && row["RoleId"].ToString() != "")
				{
					jc_MessageRead.RoleId = new Guid(row["RoleId"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					jc_MessageRead.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					jc_MessageRead.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					jc_MessageRead.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_MessageRead;
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0002FD54 File Offset: 0x0002DF54
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select MessageId,UserId,IsRead,ReadTime,RoleId,ColumnID,ColumnPath,SchoolYear ");
			stringBuilder.Append(" FROM JC_MessageRead ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), this._YunEduConnection);
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0002FDB4 File Offset: 0x0002DFB4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" MessageId,UserId,IsRead,ReadTime,RoleId,ColumnID,ColumnPath,SchoolYear ");
			stringBuilder.Append(" FROM JC_MessageRead ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), this._YunEduConnection);
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0002FE50 File Offset: 0x0002E050
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_MessageRead ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), this._YunEduConnection);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0002FEB0 File Offset: 0x0002E0B0
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.UserId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JC_MessageRead T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), this._YunEduConnection);
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0002FF6C File Offset: 0x0002E16C
		public bool ReadMessage(CodeTable.MessageType messageType, string contentId, Guid userId)
		{
			JC_Message jc_Message = new JC_Message();
			bool result = false;
			JC_Message model = jc_Message.GetModel(messageType.ToString(), contentId, userId, false);
			if (model != null)
			{
				switch (model.SendType.Value)
				{
				case 1:
				case 2:
				{
					JC_MessageRead model2 = this.GetModel(model.Id, userId);
					if (model2 != null)
					{
						model2.IsRead = true;
						model2.ReadTime = new DateTime?(DateTime.Now);
						result = this.Update(model2);
					}
					break;
				}
				case 3:
				case 4:
					result = this.Add(new JC_MessageRead
					{
						ColumnID = model.ColumnID,
						ColumnPath = model.ColumnPath,
						IsRead = true,
						MessageId = model.Id,
						ReadTime = new DateTime?(DateTime.Now),
						RoleId = Guid.Empty,
						UserId = userId,
						SchoolYear = model.SchoolYear
					});
					break;
				}
			}
			return result;
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0003006C File Offset: 0x0002E26C
		public bool GetReadStatus(CodeTable.MessageType messageType, string contentId, Guid userId)
		{
			JC_Message jc_Message = new JC_Message();
			bool result = false;
			JC_Message model = jc_Message.GetModel(messageType.ToString(), contentId, userId, false);
			if (model != null)
			{
				JC_MessageRead model2 = this.GetModel(model.Id, userId);
				result = model2.IsRead;
			}
			return result;
		}

		// Token: 0x04000013 RID: 19
		private string[] _YunEduConnection = new string[1];
	}
}
