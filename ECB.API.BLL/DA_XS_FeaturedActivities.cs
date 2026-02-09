using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200000B RID: 11
	public class DA_XS_FeaturedActivities
	{
		// Token: 0x060000EA RID: 234 RVA: 0x00011A98 File Offset: 0x0000FC98
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from DA_XS_FeaturedActivities");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00011B00 File Offset: 0x0000FD00
		public bool Add(DA_XS_FeaturedActivities model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into DA_XS_FeaturedActivities(");
			stringBuilder.Append("ID,SchoolColumnId,SchoolColumnPath,SchoolYear,TermId,GradeId,ClassId,Name,Description,CreatorUserId,CreateTime,CreatorName)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@SchoolColumnId,@SchoolColumnPath,@SchoolYear,@TermId,@GradeId,@ClassId,@Name,@Description,@CreatorUserId,@CreateTime,@CreatorName)");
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
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00011D28 File Offset: 0x0000FF28
		public bool Update(DA_XS_FeaturedActivities model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update DA_XS_FeaturedActivities set ");
			stringBuilder.Append("SchoolColumnId=@SchoolColumnId,");
			stringBuilder.Append("SchoolColumnPath=@SchoolColumnPath,");
			stringBuilder.Append("SchoolYear=@SchoolYear,");
			stringBuilder.Append("TermId=@TermId,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("Description=@Description,");
			stringBuilder.Append("CreatorUserId=@CreatorUserId,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("CreatorName=@CreatorName");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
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
				new SqlParameter("@CreatorName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.SchoolColumnId;
			array[1].Value = model.SchoolColumnPath;
			array[2].Value = model.SchoolYear;
			array[3].Value = model.TermId;
			array[4].Value = model.GradeId;
			array[5].Value = model.ClassId;
			array[6].Value = model.Name;
			array[7].Value = model.Description;
			array[8].Value = model.CreatorUserId;
			array[9].Value = model.CreateTime;
			array[10].Value = model.CreatorName;
			array[11].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00011FBC File Offset: 0x000101BC
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_XS_FeaturedActivities ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0001203C File Offset: 0x0001023C
		public bool Deleteall(Guid ID)
		{
			int num = DbHelperSQL.ExecuteSqlTran(new ArrayList
			{
				string.Format("delete from DA_XS_FeaturedActivities where ID='{0}' ", ID),
				string.Format("delete from DA_XS_GrowAttachment where RelationId ='{0}'", ID)
			}, null);
			return num > 0;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0001209C File Offset: 0x0001029C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_XS_FeaturedActivities ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x000120F8 File Offset: 0x000102F8
		public DA_XS_FeaturedActivities GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,SchoolColumnId,SchoolColumnPath,SchoolYear,TermId,GradeId,ClassId,Name,Description,CreatorUserId,CreateTime,CreatorName from DA_XS_FeaturedActivities ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DA_XS_FeaturedActivities da_XS_FeaturedActivities = new DA_XS_FeaturedActivities();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			DA_XS_FeaturedActivities result;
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

		// Token: 0x060000F1 RID: 241 RVA: 0x000121B0 File Offset: 0x000103B0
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

		// Token: 0x060000F2 RID: 242 RVA: 0x000124E8 File Offset: 0x000106E8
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

		// Token: 0x060000F3 RID: 243 RVA: 0x00012550 File Offset: 0x00010750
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

		// Token: 0x060000F4 RID: 244 RVA: 0x000125FC File Offset: 0x000107FC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DA_XS_FeaturedActivities ");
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

		// Token: 0x060000F5 RID: 245 RVA: 0x00012670 File Offset: 0x00010870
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
	}
}
