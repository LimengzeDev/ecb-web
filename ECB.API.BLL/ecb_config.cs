using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200001A RID: 26
	public class ecb_config
	{
		// Token: 0x060001CB RID: 459 RVA: 0x0001E764 File Offset: 0x0001C964
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_config");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0001E7CC File Offset: 0x0001C9CC
		public bool Add(ecb_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_config(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,AttendanceMode,StartPoint,IsContinuousSignOnce,InClassTitle,TestTitle,AfterSchoolBanner,SchoolMotto,SchoolDesc,RedFlagCount,VideoType,TeaWorkTime,TimeSpan,EnableAttedanceMode,IsArriveSchoolAttendance,IsArriveSchoolAttendance_stu,StuWorkTime,InClassAttendType)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@AttendanceMode,@StartPoint,@IsContinuousSignOnce,@InClassTitle,@TestTitle,@AfterSchoolBanner,@SchoolMotto,@SchoolDesc,@RedFlagCount,@VideoType,@TeaWorkTime,@TimeSpan,@EnableAttedanceMode,@IsArriveSchoolAttendance,@IsArriveSchoolAttendance_stu,@StuWorkTime,@InClassAttendType)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@AttendanceMode", SqlDbType.NVarChar, 2),
				new SqlParameter("@StartPoint", SqlDbType.Int, 4),
				new SqlParameter("@IsContinuousSignOnce", SqlDbType.Int, 4),
				new SqlParameter("@InClassTitle", SqlDbType.NVarChar, 50),
				new SqlParameter("@TestTitle", SqlDbType.NVarChar, 50),
				new SqlParameter("@AfterSchoolBanner", SqlDbType.NVarChar, 50),
				new SqlParameter("@SchoolMotto", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@RedFlagCount", SqlDbType.Int, 4),
				new SqlParameter("@VideoType", SqlDbType.Int, 4),
				new SqlParameter("@TeaWorkTime", SqlDbType.NVarChar, 100),
				new SqlParameter("@TimeSpan", SqlDbType.Int, 4),
				new SqlParameter("@EnableAttedanceMode", SqlDbType.NVarChar, 50),
				new SqlParameter("@IsArriveSchoolAttendance", SqlDbType.Int, 4),
				new SqlParameter("@IsArriveSchoolAttendance_stu", SqlDbType.Int, 4),
				new SqlParameter("@StuWorkTime", SqlDbType.NVarChar, 100),
				new SqlParameter("@InClassAttendType", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.AttendanceMode;
			array[4].Value = model.StartPoint;
			array[5].Value = model.IsContinuousSignOnce;
			array[6].Value = model.InClassTitle;
			array[7].Value = model.TestTitle;
			array[8].Value = model.AfterSchoolBanner;
			array[9].Value = model.SchoolMotto;
			array[10].Value = model.SchoolDesc;
			array[11].Value = model.RedFlagCount;
			array[12].Value = model.VideoType;
			array[13].Value = model.TeaWorkTime;
			array[14].Value = model.TimeSpan;
			array[15].Value = model.EnableAttedanceMode;
			array[16].Value = model.IsArriveSchoolAttendance;
			array[17].Value = model.IsArriveSchoolAttendance_stu;
			array[18].Value = model.StuWorkTime;
			array[19].Value = model.InClassAttendType;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0001EB0C File Offset: 0x0001CD0C
		public bool Update(ecb_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_config set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("AttendanceMode=@AttendanceMode,");
			stringBuilder.Append("StartPoint=@StartPoint,");
			stringBuilder.Append("IsContinuousSignOnce=@IsContinuousSignOnce,");
			stringBuilder.Append("InClassTitle=@InClassTitle,");
			stringBuilder.Append("TestTitle=@TestTitle,");
			stringBuilder.Append("AfterSchoolBanner=@AfterSchoolBanner,");
			stringBuilder.Append("SchoolMotto=@SchoolMotto,");
			stringBuilder.Append("SchoolDesc=@SchoolDesc,");
			stringBuilder.Append("RedFlagCount=@RedFlagCount,");
			stringBuilder.Append("QiniuAK=@QiniuAK,");
			stringBuilder.Append("QiniuSK=@QiniuSK,");
			stringBuilder.Append("QiniuBucket=@QiniuBucket,");
			stringBuilder.Append("QiniuDomain=@QiniuDomain,");
			stringBuilder.Append("VideoType=@VideoType,");
			stringBuilder.Append("TeaWorkTime=@TeaWorkTime,");
			stringBuilder.Append("TimeSpan=@TimeSpan,");
			stringBuilder.Append("EnableAttedanceMode=@EnableAttedanceMode,");
			stringBuilder.Append("IsArriveSchoolAttendance=@IsArriveSchoolAttendance,");
			stringBuilder.Append("IsArriveSchoolAttendance_stu=@IsArriveSchoolAttendance_stu,");
			stringBuilder.Append("StuWorkTime=@StuWorkTime,");
			stringBuilder.Append("InClassAttendType=@InClassAttendType");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@AttendanceMode", SqlDbType.NVarChar, 2),
				new SqlParameter("@StartPoint", SqlDbType.Int, 4),
				new SqlParameter("@IsContinuousSignOnce", SqlDbType.Int, 4),
				new SqlParameter("@InClassTitle", SqlDbType.NVarChar, 50),
				new SqlParameter("@TestTitle", SqlDbType.NVarChar, 50),
				new SqlParameter("@AfterSchoolBanner", SqlDbType.NVarChar, 50),
				new SqlParameter("@SchoolMotto", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@RedFlagCount", SqlDbType.Int, 4),
				new SqlParameter("@QiniuAK", SqlDbType.NVarChar, 255),
				new SqlParameter("@QiniuSK", SqlDbType.NVarChar, 255),
				new SqlParameter("@QiniuBucket", SqlDbType.NVarChar, 255),
				new SqlParameter("@QiniuDomain", SqlDbType.NVarChar, 255),
				new SqlParameter("@VideoType", SqlDbType.Int, 4),
				new SqlParameter("@TeaWorkTime", SqlDbType.NVarChar, 100),
				new SqlParameter("@TimeSpan", SqlDbType.Int, 4),
				new SqlParameter("@EnableAttedanceMode", SqlDbType.NVarChar, 50),
				new SqlParameter("@IsArriveSchoolAttendance", SqlDbType.Int, 4),
				new SqlParameter("@IsArriveSchoolAttendance_stu", SqlDbType.Int, 4),
				new SqlParameter("@StuWorkTime", SqlDbType.NVarChar, 100),
				new SqlParameter("@InClassAttendType", SqlDbType.Int, 4),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.AttendanceMode;
			array[3].Value = model.StartPoint;
			array[4].Value = model.IsContinuousSignOnce;
			array[5].Value = model.InClassTitle;
			array[6].Value = model.TestTitle;
			array[7].Value = model.AfterSchoolBanner;
			array[8].Value = model.SchoolMotto;
			array[9].Value = model.SchoolDesc;
			array[10].Value = model.RedFlagCount;
			array[11].Value = model.QiniuAK;
			array[12].Value = model.QiniuSK;
			array[13].Value = model.QiniuBucket;
			array[14].Value = model.QiniuDomain;
			array[15].Value = model.VideoType;
			array[16].Value = model.TeaWorkTime;
			array[17].Value = model.TimeSpan;
			array[18].Value = model.EnableAttedanceMode;
			array[19].Value = model.IsArriveSchoolAttendance;
			array[20].Value = model.IsArriveSchoolAttendance_stu;
			array[21].Value = model.StuWorkTime;
			array[22].Value = model.InClassAttendType;
			array[23].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0001EFE4 File Offset: 0x0001D1E4
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_config ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0001F064 File Offset: 0x0001D264
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_config ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0001F0C0 File Offset: 0x0001D2C0
		public ecb_config GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from ecb_config ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_config ecb_config = new ecb_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_config result;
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

		// Token: 0x060001D1 RID: 465 RVA: 0x0001F178 File Offset: 0x0001D378
		public ecb_config DataRowToModel(DataRow row)
		{
			ecb_config ecb_config = new ecb_config();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					ecb_config.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_config.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_config.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["AttendanceMode"] != null)
				{
					ecb_config.AttendanceMode = row["AttendanceMode"].ToString();
				}
				if (row["StartPoint"] != null && row["StartPoint"].ToString() != "")
				{
					ecb_config.StartPoint = new int?(int.Parse(row["StartPoint"].ToString()));
				}
				if (row["IsContinuousSignOnce"] != null && row["IsContinuousSignOnce"].ToString() != "")
				{
					ecb_config.IsContinuousSignOnce = new int?(int.Parse(row["IsContinuousSignOnce"].ToString()));
				}
				if (row["InClassTitle"] != null)
				{
					ecb_config.InClassTitle = row["InClassTitle"].ToString();
				}
				if (row["TestTitle"] != null)
				{
					ecb_config.TestTitle = row["TestTitle"].ToString();
				}
				if (row["AfterSchoolBanner"] != null)
				{
					ecb_config.AfterSchoolBanner = row["AfterSchoolBanner"].ToString();
				}
				if (row["SchoolMotto"] != null)
				{
					ecb_config.SchoolMotto = row["SchoolMotto"].ToString();
				}
				if (row["SchoolDesc"] != null)
				{
					ecb_config.SchoolDesc = row["SchoolDesc"].ToString();
				}
				if (row["RedFlagCount"] != null && row["RedFlagCount"].ToString() != "")
				{
					ecb_config.RedFlagCount = new int?(int.Parse(row["RedFlagCount"].ToString()));
				}
				if (row["QiniuAK"] != null)
				{
					ecb_config.QiniuAK = row["QiniuAK"].ToString();
				}
				if (row["QiniuSK"] != null)
				{
					ecb_config.QiniuSK = row["QiniuSK"].ToString();
				}
				if (row["QiniuBucket"] != null)
				{
					ecb_config.QiniuBucket = row["QiniuBucket"].ToString();
				}
				if (row["QiniuDomain"] != null)
				{
					ecb_config.QiniuDomain = row["QiniuDomain"].ToString();
				}
				if (row["VideoType"] != null && row["VideoType"].ToString() != "")
				{
					ecb_config.VideoType = new int?(int.Parse(row["VideoType"].ToString()));
				}
				if (row["TeaWorkTime"] != null)
				{
					ecb_config.TeaWorkTime = row["TeaWorkTime"].ToString();
				}
				if (row["TimeSpan"] != null && row["TimeSpan"].ToString() != "")
				{
					ecb_config.TimeSpan = new int?(int.Parse(row["TimeSpan"].ToString()));
				}
				if (row["EnableAttedanceMode"] != null)
				{
					ecb_config.EnableAttedanceMode = row["EnableAttedanceMode"].ToString();
				}
				if (row["IsArriveSchoolAttendance"] != null && row["IsArriveSchoolAttendance"].ToString() != "")
				{
					ecb_config.IsArriveSchoolAttendance = int.Parse(row["IsArriveSchoolAttendance"].ToString());
				}
				if (row["IsArriveSchoolAttendance_stu"] != null && row["IsArriveSchoolAttendance_stu"].ToString() != "")
				{
					ecb_config.IsArriveSchoolAttendance_stu = int.Parse(row["IsArriveSchoolAttendance_stu"].ToString());
				}
				if (row["StuWorkTime"] != null)
				{
					ecb_config.StuWorkTime = row["StuWorkTime"].ToString();
				}
				if (row["InClassAttendType"] != null && row["InClassAttendType"].ToString() != "")
				{
					ecb_config.InClassAttendType = int.Parse(row["InClassAttendType"].ToString());
				}
			}
			return ecb_config;
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0001F734 File Offset: 0x0001D934
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM ecb_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0001F79C File Offset: 0x0001D99C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM ecb_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0001F848 File Offset: 0x0001DA48
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_config ");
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

		// Token: 0x060001D5 RID: 469 RVA: 0x0001F8BC File Offset: 0x0001DABC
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
			stringBuilder.Append(")AS Row, T.*  from ecb_config T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0001F980 File Offset: 0x0001DB80
		public DataSet GetConfigList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 1 a.*,(SELECT DictText FROM dbo.Site_Dictionary v WHERE v.DictTypeId=93 and v.DictValue=a.AttendanceMode) as Name, ");
			stringBuilder.Append(" STUFF(( SELECT ',' + v.DictText FROM dbo.Site_Dictionary v  WHERE v.DictTypeId=93 and PATINDEX('%,' + RTRIM(v.DictValue) + ',%',',' + replace(a.EnableAttedanceMode,'|',',') + ',')>0  FOR XML PATH('') ), 1, 1, '') enableName");
			stringBuilder.Append(" FROM ecb_config a ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0001F9F4 File Offset: 0x0001DBF4
		public ecb_config GetModel(int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from ecb_config ");
			stringBuilder.Append(" where ColumnId=@ColumnId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnId;
			ecb_config ecb_config = new ecb_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_config result;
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

		// Token: 0x060001D8 RID: 472 RVA: 0x0001FAAC File Offset: 0x0001DCAC
		public DataSet GetClassCount(int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 1 ClassCount from JC_GradeInfos a right join  ");
			stringBuilder.Append(" (select GradeId,COUNT(1) as ClassCount from JC_ClassInfos ");
			stringBuilder.Append(" where GradeId in (select ID from JC_GradeInfos where TermID=(select ID from JC_TermInfos where SchoolColumnId=" + ColumnId + " and IsCurrentTerm=1)) ");
			stringBuilder.Append(" group by GradeId) b on a.ID=b.GradeId order by ClassCount desc ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
