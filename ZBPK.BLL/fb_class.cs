using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using ZBPK.Model;

namespace ZBPK.BLL
{
	// Token: 0x02000002 RID: 2
	public class fb_class
	{
		// Token: 0x06000002 RID: 2 RVA: 0x0000205C File Offset: 0x0000025C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from fb_class");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020C4 File Offset: 0x000002C4
		public bool Add(fb_class model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into fb_class(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,TermId,GradeId,ClassName,OrderId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@TermId,@GradeId,@ClassName,@OrderId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassName", SqlDbType.NVarChar, 50),
				new SqlParameter("@OrderId", SqlDbType.Int, 4)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TermId;
			array[4].Value = model.GradeId;
			array[5].Value = model.ClassName;
			array[6].Value = model.OrderId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002238 File Offset: 0x00000438
		public bool Update(fb_class model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update fb_class set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TermId=@TermId,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("ClassName=@ClassName,");
			stringBuilder.Append("OrderId=@OrderId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassName", SqlDbType.NVarChar, 50),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.TermId;
			array[3].Value = model.GradeId;
			array[4].Value = model.ClassName;
			array[5].Value = model.OrderId;
			array[6].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000023DC File Offset: 0x000005DC
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from fb_class ");
			stringBuilder.Append(" where Id=@Id ");
			stringBuilder.Append(" UPDATE  fb_students SET ClassId='" + Guid.Empty + "'");
			stringBuilder.Append(" where ClassId=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002488 File Offset: 0x00000688
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from fb_class ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000024E4 File Offset: 0x000006E4
		public fb_class GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,TermId,GradeId,ClassName,OrderId from fb_class ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			fb_class fb_class = new fb_class();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			fb_class result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000259C File Offset: 0x0000079C
		public fb_class DataRowToModel(DataRow row)
		{
			fb_class fb_class = new fb_class();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					fb_class.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					fb_class.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					fb_class.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					fb_class.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					fb_class.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassName"] != null)
				{
					fb_class.ClassName = row["ClassName"].ToString();
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					fb_class.OrderId = int.Parse(row["OrderId"].ToString());
				}
			}
			return fb_class;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000027A8 File Offset: 0x000009A8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,TermId,GradeId,ClassName,OrderId ");
			stringBuilder.Append(" FROM fb_class ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002810 File Offset: 0x00000A10
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,TermId,GradeId,ClassName,OrderId ");
			stringBuilder.Append(" FROM fb_class ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000028BC File Offset: 0x00000ABC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM fb_class ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002930 File Offset: 0x00000B30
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from fb_class T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000029F4 File Offset: 0x00000BF4
		public DataSet GetClass(int ColumnId, Guid TermId, Guid GradeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ColumnId;
			array[1].Value = TermId;
			array[2].Value = GradeId;
			stringBuilder.Append("select Id,ColumnId,ColumnPath,TermId,GradeId,ClassName,OrderId ");
			stringBuilder.Append(" FROM fb_class ");
			stringBuilder.Append("WHERE ColumnId=@ColumnId and TermId=@TermId AND GradeId=@GradeId ");
			stringBuilder.Append("ORDER BY OrderId");
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002AB0 File Offset: 0x00000CB0
		public bool Delete(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from fb_class ");
			stringBuilder.Append(" where " + strWhere);
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002B08 File Offset: 0x00000D08
		public bool Exists(Guid Id, Guid GradeId, string ClassName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from fb_class");
			stringBuilder.Append(" where Id!=@Id and GradeId=@GradeId and ClassName=@ClassName ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = Id;
			array[1].Value = GradeId;
			array[2].Value = ClassName;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002BAC File Offset: 0x00000DAC
		public string GetClassName(string GradeCode, string GradeName, int ClassNo)
		{
			switch (GradeCode)
			{
			case "01":
				return "托（" + ClassNo + "）班";
			case "02":
				return "小（" + ClassNo + "）班";
			case "03":
				return "中（" + ClassNo + "）班";
			case "04":
				return "大（" + ClassNo + "）班";
			case "05":
				return "学前（" + ClassNo + "）班";
			case "11":
				return "一（" + ClassNo + "）班";
			case "12":
				return "二（" + ClassNo + "）班";
			case "13":
				return "三（" + ClassNo + "）班";
			case "14":
				return "四（" + ClassNo + "）班";
			case "15":
				return "五（" + ClassNo + "）班";
			case "16":
				return "六（" + ClassNo + "）班";
			case "21":
				return "初一（" + ClassNo + "）班";
			case "22":
				return "初二（" + ClassNo + "）班";
			case "23":
				return "初三（" + ClassNo + "）班";
			case "31":
				return "高一（" + ClassNo + "）班";
			case "32":
				return "高二（" + ClassNo + "）班";
			case "33":
				return "高三（" + ClassNo + "）班";
			case "41":
				return "大一（" + ClassNo + "）班";
			case "42":
				return "大二（" + ClassNo + "）班";
			case "43":
				return "大三（" + ClassNo + "）班";
			case "44":
				return "大四（" + ClassNo + "）班";
			}
			return string.Concat(new object[]
			{
				GradeName,
				"（",
				ClassNo,
				"）班"
			});
		}
	}
}
