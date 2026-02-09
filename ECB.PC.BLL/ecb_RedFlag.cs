using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200002F RID: 47
	public class ecb_RedFlag
	{
		// Token: 0x06000274 RID: 628 RVA: 0x00023A94 File Offset: 0x00021C94
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_RedFlag");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00023AF8 File Offset: 0x00021CF8
		public bool Add(ecb_RedFlag model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_RedFlag(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,ClassId,TermId,CreateTime,IsEnabled)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@ClassId,@TermId,@CreateTime,@IsEnabled)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@IsEnabled", SqlDbType.Bit, 1)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.ClassId;
			array[4].Value = model.TermId;
			array[5].Value = model.CreateTime;
			array[6].Value = model.IsEnabled;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00023C60 File Offset: 0x00021E60
		public bool Update(ecb_RedFlag model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_RedFlag set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("TermId=@TermId,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("IsEnabled=@IsEnabled");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@IsEnabled", SqlDbType.Bit, 1),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.ClassId;
			array[3].Value = model.TermId;
			array[4].Value = model.CreateTime;
			array[5].Value = model.IsEnabled;
			array[6].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00023DFC File Offset: 0x00021FFC
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_RedFlag ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00023E74 File Offset: 0x00022074
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_RedFlag ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00023ECC File Offset: 0x000220CC
		public ecb_RedFlag GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,ClassId,TermId,CreateTime,IsEnabled from ecb_RedFlag ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_RedFlag ecb_RedFlag = new ecb_RedFlag();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_RedFlag result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00023F7C File Offset: 0x0002217C
		public ecb_RedFlag GetModelByClass(Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,ClassId,TermId,CreateTime,IsEnabled from ecb_RedFlag ");
			stringBuilder.Append(" where ClassId=@ClassId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ClassId;
			ecb_RedFlag ecb_RedFlag = new ecb_RedFlag();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_RedFlag result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0002402C File Offset: 0x0002222C
		public ecb_RedFlag DataRowToModel(DataRow row)
		{
			ecb_RedFlag ecb_RedFlag = new ecb_RedFlag();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_RedFlag.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_RedFlag.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_RedFlag.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag5)
				{
					ecb_RedFlag.ClassId = new Guid(row["ClassId"].ToString());
				}
				bool flag6 = row["TermId"] != null && row["TermId"].ToString() != "";
				if (flag6)
				{
					ecb_RedFlag.TermId = new Guid(row["TermId"].ToString());
				}
				bool flag7 = row["CreateTime"] != null && row["CreateTime"].ToString() != "";
				if (flag7)
				{
					ecb_RedFlag.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
				bool flag8 = row["IsEnabled"] != null && row["IsEnabled"].ToString() != "";
				if (flag8)
				{
					bool flag9 = row["IsEnabled"].ToString() == "1" || row["IsEnabled"].ToString().ToLower() == "true";
					if (flag9)
					{
						ecb_RedFlag.IsEnabled = true;
					}
					else
					{
						ecb_RedFlag.IsEnabled = false;
					}
				}
			}
			return ecb_RedFlag;
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00024290 File Offset: 0x00022490
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,ClassId,TermId,CreateTime,IsEnabled ");
			stringBuilder.Append(" FROM ecb_RedFlag ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600027D RID: 637 RVA: 0x000242F4 File Offset: 0x000224F4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,ClassId,TermId,CreateTime,IsEnabled ");
			stringBuilder.Append(" FROM ecb_RedFlag ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00024398 File Offset: 0x00022598
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_RedFlag ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00024408 File Offset: 0x00022608
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_RedFlag T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
