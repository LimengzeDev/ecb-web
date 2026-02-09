using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using ZBPK.Model;

namespace ZBPK.BLL
{
	// Token: 0x0200000E RID: 14
	public class xk_select_config
	{
		// Token: 0x060000C0 RID: 192 RVA: 0x0000B194 File Offset: 0x00009394
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from xk_select_config");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x0000B1FC File Offset: 0x000093FC
		public bool Add(xk_select_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into xk_select_config(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,TermId,GradeId,SelectNum,IsEnable,BeginTime,EndTime,Notice,Subjects,RuleCode,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@TermId,@GradeId,@SelectNum,@IsEnable,@BeginTime,@EndTime,@Notice,@Subjects,@RuleCode,@CreateTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SelectNum", SqlDbType.Int, 4),
				new SqlParameter("@IsEnable", SqlDbType.Bit, 1),
				new SqlParameter("@BeginTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@Notice", SqlDbType.NVarChar, -1),
				new SqlParameter("@Subjects", SqlDbType.NVarChar, 100),
				new SqlParameter("@RuleCode", SqlDbType.Int, 4),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TermId;
			array[4].Value = model.GradeId;
			array[5].Value = model.SelectNum;
			array[6].Value = model.IsEnable;
			array[7].Value = model.BeginTime;
			array[8].Value = model.EndTime;
			array[9].Value = model.Notice;
			array[10].Value = model.Subjects;
			array[11].Value = model.RuleCode;
			array[12].Value = model.CreateTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000B448 File Offset: 0x00009648
		public bool Update(xk_select_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update xk_select_config set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TermId=@TermId,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("SelectNum=@SelectNum,");
			stringBuilder.Append("IsEnable=@IsEnable,");
			stringBuilder.Append("BeginTime=@BeginTime,");
			stringBuilder.Append("EndTime=@EndTime,");
			stringBuilder.Append("Notice=@Notice,");
			stringBuilder.Append("Subjects=@Subjects,");
			stringBuilder.Append("RuleCode=@RuleCode,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SelectNum", SqlDbType.Int, 4),
				new SqlParameter("@IsEnable", SqlDbType.Bit, 1),
				new SqlParameter("@BeginTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@Notice", SqlDbType.NVarChar, -1),
				new SqlParameter("@Subjects", SqlDbType.NVarChar, 100),
				new SqlParameter("@RuleCode", SqlDbType.Int, 4),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.TermId;
			array[3].Value = model.GradeId;
			array[4].Value = model.SelectNum;
			array[5].Value = model.IsEnable;
			array[6].Value = model.BeginTime;
			array[7].Value = model.EndTime;
			array[8].Value = model.Notice;
			array[9].Value = model.Subjects;
			array[10].Value = model.RuleCode;
			array[11].Value = model.CreateTime;
			array[12].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000B70C File Offset: 0x0000990C
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xk_select_config ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000B78C File Offset: 0x0000998C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xk_select_config ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000B7E8 File Offset: 0x000099E8
		public xk_select_config GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from xk_select_config ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			xk_select_config xk_select_config = new xk_select_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			xk_select_config result;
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

		// Token: 0x060000C6 RID: 198 RVA: 0x0000B8A0 File Offset: 0x00009AA0
		public xk_select_config DataRowToModel(DataRow row)
		{
			xk_select_config xk_select_config = new xk_select_config();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					xk_select_config.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					xk_select_config.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					xk_select_config.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					xk_select_config.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					xk_select_config.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["SelectNum"] != null && row["SelectNum"].ToString() != "")
				{
					xk_select_config.SelectNum = new int?(int.Parse(row["SelectNum"].ToString()));
				}
				if (row["IsEnable"] != null && row["IsEnable"].ToString() != "")
				{
					if (row["IsEnable"].ToString() == "1" || row["IsEnable"].ToString().ToLower() == "true")
					{
						xk_select_config.IsEnable = true;
					}
					else
					{
						xk_select_config.IsEnable = false;
					}
				}
				if (row["BeginTime"] != null && row["BeginTime"].ToString() != "")
				{
					xk_select_config.BeginTime = new DateTime?(DateTime.Parse(row["BeginTime"].ToString()));
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					xk_select_config.EndTime = new DateTime?(DateTime.Parse(row["EndTime"].ToString()));
				}
				if (row["Notice"] != null)
				{
					xk_select_config.Notice = row["Notice"].ToString();
				}
				if (row["Subjects"] != null)
				{
					xk_select_config.Subjects = row["Subjects"].ToString();
				}
				if (row["RuleCode"] != null && row["RuleCode"].ToString() != "")
				{
					xk_select_config.RuleCode = new int?(int.Parse(row["RuleCode"].ToString()));
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					xk_select_config.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
			}
			return xk_select_config;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000BCC8 File Offset: 0x00009EC8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM xk_select_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000BD30 File Offset: 0x00009F30
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM xk_select_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000BDDC File Offset: 0x00009FDC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM xk_select_config ");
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

		// Token: 0x060000CA RID: 202 RVA: 0x0000BE50 File Offset: 0x0000A050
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
			stringBuilder.Append(")AS Row, T.*  from xk_select_config T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000BF14 File Offset: 0x0000A114
		public xk_select_config GetModel(Guid TermId, Guid GradeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from xk_select_config ");
			stringBuilder.Append(" where TermId=@TermId AND GradeId=@GradeId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TermId;
			array[1].Value = GradeId;
			xk_select_config xk_select_config = new xk_select_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			xk_select_config result;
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

		// Token: 0x060000CC RID: 204 RVA: 0x0000BFF0 File Offset: 0x0000A1F0
		public bool DeleteRelated(Guid TermId, Guid GradeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("BEGIN TRAN");
			stringBuilder.AppendLine("DELETE FROM xk_select_config WHERE TermId=@TermId AND GradeId=@GradeId");
			stringBuilder.AppendLine("DELETE FROM xk_course WHERE TermId=@TermId AND GradeId=@GradeId");
			stringBuilder.AppendLine("DELETE FROM pk_Score WHERE TermId=@TermId AND StudentId IN(SELECT ID FROM JC_StudentInfos WHERE GradeID=@GradeId)");
			stringBuilder.AppendLine("DELETE FROM fb_students WHERE TermId=@TermId AND GradeId=@GradeId");
			stringBuilder.AppendLine("DELETE FROM xk_record WHERE TermId=@TermId AND StudentId IN(SELECT ID FROM JC_StudentInfos WHERE GradeID=@GradeId)");
			stringBuilder.AppendLine("DELETE FROM fb_class WHERE TermId=@TermId AND GradeId=@GradeId");
			stringBuilder.AppendLine("COMMIT");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TermId;
			array[1].Value = GradeId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
