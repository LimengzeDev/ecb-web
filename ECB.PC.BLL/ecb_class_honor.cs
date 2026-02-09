using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000010 RID: 16
	public class ecb_class_honor
	{
		// Token: 0x060000C4 RID: 196 RVA: 0x0000D38C File Offset: 0x0000B58C
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_class_honor");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000D3F0 File Offset: 0x0000B5F0
		public bool Add(ecb_class_honor model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_class_honor(");
			stringBuilder.Append("ID,ColumnID,ColumnPath,ClassId,AwardsName,TypeCode,LeveCode,RankCode,AwardsDate,AwardsDesc,CreatDate,LastEditDate,LastEditBy,is_show,is_top)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnID,@ColumnPath,@ClassId,@AwardsName,@TypeCode,@LeveCode,@RankCode,@AwardsDate,@AwardsDesc,@CreatDate,@LastEditDate,@LastEditBy,@is_show,@is_top)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AwardsName", SqlDbType.NVarChar, 50),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LeveCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@RankCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@AwardsDate", SqlDbType.DateTime),
				new SqlParameter("@AwardsDesc", SqlDbType.NVarChar, 255),
				new SqlParameter("@CreatDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@is_show", SqlDbType.Int, 4),
				new SqlParameter("@is_top", SqlDbType.Int, 4)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.ClassId;
			array[4].Value = model.AwardsName;
			array[5].Value = model.TypeCode;
			array[6].Value = model.LeveCode;
			array[7].Value = model.RankCode;
			array[8].Value = model.AwardsDate;
			array[9].Value = model.AwardsDesc;
			array[10].Value = model.CreatDate;
			array[11].Value = model.LastEditDate;
			array[12].Value = model.LastEditBy;
			array[13].Value = model.is_show;
			array[14].Value = model.is_top;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000D670 File Offset: 0x0000B870
		public bool Update(ecb_class_honor model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_class_honor set ");
			stringBuilder.Append("ColumnID=@ColumnID,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("AwardsName=@AwardsName,");
			stringBuilder.Append("TypeCode=@TypeCode,");
			stringBuilder.Append("LeveCode=@LeveCode,");
			stringBuilder.Append("RankCode=@RankCode,");
			stringBuilder.Append("AwardsDate=@AwardsDate,");
			stringBuilder.Append("AwardsDesc=@AwardsDesc,");
			stringBuilder.Append("CreatDate=@CreatDate,");
			stringBuilder.Append("LastEditDate=@LastEditDate,");
			stringBuilder.Append("LastEditBy=@LastEditBy,");
			stringBuilder.Append("is_show=@is_show,");
			stringBuilder.Append("is_top=@is_top");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AwardsName", SqlDbType.NVarChar, 50),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LeveCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@RankCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@AwardsDate", SqlDbType.DateTime),
				new SqlParameter("@AwardsDesc", SqlDbType.NVarChar, 255),
				new SqlParameter("@CreatDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@is_show", SqlDbType.Int, 4),
				new SqlParameter("@is_top", SqlDbType.Int, 4),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnID;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.ClassId;
			array[3].Value = model.AwardsName;
			array[4].Value = model.TypeCode;
			array[5].Value = model.LeveCode;
			array[6].Value = model.RankCode;
			array[7].Value = model.AwardsDate;
			array[8].Value = model.AwardsDesc;
			array[9].Value = model.CreatDate;
			array[10].Value = model.LastEditDate;
			array[11].Value = model.LastEditBy;
			array[12].Value = model.is_show;
			array[13].Value = model.is_top;
			array[14].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000D980 File Offset: 0x0000BB80
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_class_honor ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000D9F8 File Offset: 0x0000BBF8
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_class_honor ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000DA50 File Offset: 0x0000BC50
		public ecb_class_honor GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnID,ColumnPath,ClassId,AwardsName,TypeCode,LeveCode,RankCode,AwardsDate,AwardsDesc,CreatDate,LastEditDate,LastEditBy,is_show,is_top from ecb_class_honor ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_class_honor ecb_class_honor = new ecb_class_honor();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_class_honor result;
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

		// Token: 0x060000CA RID: 202 RVA: 0x0000DB00 File Offset: 0x0000BD00
		public ecb_class_honor DataRowToModel(DataRow row)
		{
			ecb_class_honor ecb_class_honor = new ecb_class_honor();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					ecb_class_honor.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["ColumnID"] != null && row["ColumnID"].ToString() != "";
				if (flag3)
				{
					ecb_class_honor.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_class_honor.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag5)
				{
					ecb_class_honor.ClassId = new Guid(row["ClassId"].ToString());
				}
				bool flag6 = row["AwardsName"] != null;
				if (flag6)
				{
					ecb_class_honor.AwardsName = row["AwardsName"].ToString();
				}
				bool flag7 = row["TypeCode"] != null;
				if (flag7)
				{
					ecb_class_honor.TypeCode = row["TypeCode"].ToString();
				}
				bool flag8 = row["LeveCode"] != null;
				if (flag8)
				{
					ecb_class_honor.LeveCode = row["LeveCode"].ToString();
				}
				bool flag9 = row["RankCode"] != null;
				if (flag9)
				{
					ecb_class_honor.RankCode = row["RankCode"].ToString();
				}
				bool flag10 = row["AwardsDate"] != null && row["AwardsDate"].ToString() != "";
				if (flag10)
				{
					ecb_class_honor.AwardsDate = new DateTime?(DateTime.Parse(row["AwardsDate"].ToString()));
				}
				bool flag11 = row["AwardsDesc"] != null;
				if (flag11)
				{
					ecb_class_honor.AwardsDesc = row["AwardsDesc"].ToString();
				}
				bool flag12 = row["CreatDate"] != null && row["CreatDate"].ToString() != "";
				if (flag12)
				{
					ecb_class_honor.CreatDate = new DateTime?(DateTime.Parse(row["CreatDate"].ToString()));
				}
				bool flag13 = row["LastEditDate"] != null && row["LastEditDate"].ToString() != "";
				if (flag13)
				{
					ecb_class_honor.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				bool flag14 = row["LastEditBy"] != null && row["LastEditBy"].ToString() != "";
				if (flag14)
				{
					ecb_class_honor.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
				bool flag15 = row["is_show"] != null && row["is_show"].ToString() != "";
				if (flag15)
				{
					ecb_class_honor.is_show = new int?(int.Parse(row["is_show"].ToString()));
				}
				bool flag16 = row["is_top"] != null && row["is_top"].ToString() != "";
				if (flag16)
				{
					ecb_class_honor.is_top = new int?(int.Parse(row["is_top"].ToString()));
				}
			}
			return ecb_class_honor;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000DF10 File Offset: 0x0000C110
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnID,ColumnPath,ClassId,AwardsName,TypeCode,LeveCode,RankCode,AwardsDate,AwardsDesc,CreatDate,LastEditDate,LastEditBy,is_show,is_top ");
			stringBuilder.Append(" FROM ecb_class_honor ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000DF74 File Offset: 0x0000C174
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnID,ColumnPath,ClassId,AwardsName,TypeCode,LeveCode,RankCode,AwardsDate,AwardsDesc,CreatDate,LastEditDate,LastEditBy,is_show,is_top ");
			stringBuilder.Append(" FROM ecb_class_honor ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000E018 File Offset: 0x0000C218
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_class_honor ");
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

		// Token: 0x060000CE RID: 206 RVA: 0x0000E088 File Offset: 0x0000C288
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_class_honor T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0000E154 File Offset: 0x0000C354
		public DataSet GetSchool(int ColumnID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM [BM_Areas] ");
			bool flag = ColumnID > 0;
			if (flag)
			{
				stringBuilder.Append(" where ColumnID=" + ColumnID.ToString());
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000E1B4 File Offset: 0x0000C3B4
		public DataSet GetDetail(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.DictText AS TypeName,c.DictText AS LeveName,d.DictText AS RankName,e.ClassName ");
			stringBuilder.Append(" FROM dbo.ecb_class_honor a LEFT JOIN Site_Dictionary b ON a.TypeCode=b.DictValue AND b.DictTypeId=20 LEFT JOIN Site_Dictionary c ON a.LeveCode=c.DictValue AND c.DictTypeId=22 LEFT JOIN Site_Dictionary d ON a.RankCode=d.DictValue AND d.DictTypeId=23 left join JC_ClassInfos e on a.ClassId=e.ID");
			bool flag = ID != Guid.Empty;
			if (flag)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				string str = " where a.ID='";
				Guid guid = ID;
				stringBuilder2.Append(str + guid.ToString() + "'");
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000E228 File Offset: 0x0000C428
		public DataSet showGC(Guid ClassId, string SchoolColumnPath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_ClassInfos ");
			bool flag = ClassId != Guid.Empty;
			if (flag)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				string str = " where ID='";
				Guid guid = ClassId;
				stringBuilder2.Append(str + guid.ToString() + "'");
			}
			bool flag2 = !string.IsNullOrEmpty(SchoolColumnPath);
			if (flag2)
			{
				stringBuilder.Append(" and SchoolColumnPath='" + SchoolColumnPath + "'");
			}
			stringBuilder.Append("and SchoolYear='" + ecb_class_honor.getNowYear() + "'");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000E2E0 File Offset: 0x0000C4E0
		public static string getNowYear()
		{
			string text = DateTime.Now.ToString("yyyy");
			string str = (int.Parse(text) - 1).ToString();
			return str + "-" + text;
		}
	}
}
