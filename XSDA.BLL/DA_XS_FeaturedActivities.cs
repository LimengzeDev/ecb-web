using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSDA.Model;
using YunEdu.DBUtility;

namespace XSDA.BLL
{
	// Token: 0x02000010 RID: 16
	public class DA_XS_FeaturedActivities
	{
		// Token: 0x060000C2 RID: 194 RVA: 0x0000B98C File Offset: 0x00009B8C
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_DA_XS_FeaturedActivities_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000B9D8 File Offset: 0x00009BD8
		public bool Add(DA_XS_FeaturedActivities model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolYear", SqlDbType.NChar, 10),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 100),
				new SqlParameter("@Description", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreatorName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.SchoolYear;
			array[4].Value = model.TermId;
			array[5].Value = model.GradeId;
			array[6].Value = model.ClassId;
			array[7].Value = model.Name;
			array[8].Value = model.Description;
			array[9].Value = model.CreatorUserId;
			array[10].Value = model.CreateTime;
			array[11].Value = model.CreatorName;
			int num;
			DbHelperSQL.RunProcedure("UP_DA_XS_FeaturedActivities_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000BB9C File Offset: 0x00009D9C
		public bool Update(DA_XS_FeaturedActivities model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolYear", SqlDbType.NChar, 10),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 100),
				new SqlParameter("@Description", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreatorName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.SchoolYear;
			array[4].Value = model.TermId;
			array[5].Value = model.GradeId;
			array[6].Value = model.ClassId;
			array[7].Value = model.Name;
			array[8].Value = model.Description;
			array[9].Value = model.CreatorUserId;
			array[10].Value = model.CreateTime;
			array[11].Value = model.CreatorName;
			DbHelperSQL.RunProcedure("UP_DA_XS_FeaturedActivities_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000BD64 File Offset: 0x00009F64
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_DA_XS_FeaturedActivities_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000BDB4 File Offset: 0x00009FB4
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_XS_FeaturedActivities ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000BE00 File Offset: 0x0000A000
		public DA_XS_FeaturedActivities GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new DA_XS_FeaturedActivities();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_DA_XS_FeaturedActivities_GetModel", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000BE88 File Offset: 0x0000A088
		public DA_XS_FeaturedActivities DataRowToModel(DataRow row)
		{
			DA_XS_FeaturedActivities da_XS_FeaturedActivities = new DA_XS_FeaturedActivities();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					da_XS_FeaturedActivities.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					da_XS_FeaturedActivities.SchoolColumnId = new int?(int.Parse(row["SchoolColumnId"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					da_XS_FeaturedActivities.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					da_XS_FeaturedActivities.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					da_XS_FeaturedActivities.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					da_XS_FeaturedActivities.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					da_XS_FeaturedActivities.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["Name"] != null)
				{
					da_XS_FeaturedActivities.Name = row["Name"].ToString();
				}
				if (row["Description"] != null)
				{
					da_XS_FeaturedActivities.Description = row["Description"].ToString();
				}
				if (row["CreatorUserId"] != null && row["CreatorUserId"].ToString() != "")
				{
					da_XS_FeaturedActivities.CreatorUserId = new Guid(row["CreatorUserId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					da_XS_FeaturedActivities.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["CreatorName"] != null)
				{
					da_XS_FeaturedActivities.CreatorName = row["CreatorName"].ToString();
				}
			}
			return da_XS_FeaturedActivities;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000C138 File Offset: 0x0000A338
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnId,SchoolColumnPath,SchoolYear,TermId,GradeId,ClassId,Name,Description,CreatorUserId,CreateTime,CreatorName ");
			stringBuilder.Append(" FROM DA_XS_FeaturedActivities ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000C194 File Offset: 0x0000A394
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnId,SchoolColumnPath,SchoolYear,TermId,GradeId,ClassId,Name,Description,CreatorUserId,CreateTime,CreatorName ");
			stringBuilder.Append(" FROM DA_XS_FeaturedActivities ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000C22C File Offset: 0x0000A42C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DA_XS_FeaturedActivities ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000C288 File Offset: 0x0000A488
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from DA_XS_FeaturedActivities T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000C33C File Offset: 0x0000A53C
		public DataSet GetListById(string TermId, string ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select FilePath,FileName,Name,Description from");
			stringBuilder.Append(" DA_XS_FeaturedActivities a left join DA_XS_GrowAttachment b on a.ID=b.RelationId where 1=1 ");
			if (TermId.Trim() != "")
			{
				stringBuilder.Append(" and TermId = '" + TermId + "'");
			}
			if (ClassId.Trim() != "")
			{
				stringBuilder.Append(" and ClassId = '" + ClassId + "'");
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
