using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.Xsl;
using Microsoft.Win32;

namespace HtmlAgilityPack
{
	// Token: 0x0200001A RID: 26
	public class HtmlWeb
	{
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600015E RID: 350 RVA: 0x000098E0 File Offset: 0x00007AE0
		internal static Dictionary<string, string> MimeTypes
		{
			get
			{
				if (HtmlWeb._mimeTypes != null)
				{
					return HtmlWeb._mimeTypes;
				}
				HtmlWeb._mimeTypes = new Dictionary<string, string>();
				HtmlWeb._mimeTypes.Add(".3dm", "x-world/x-3dmf");
				HtmlWeb._mimeTypes.Add(".3dmf", "x-world/x-3dmf");
				HtmlWeb._mimeTypes.Add(".a", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".aab", "application/x-authorware-bin");
				HtmlWeb._mimeTypes.Add(".aam", "application/x-authorware-map");
				HtmlWeb._mimeTypes.Add(".aas", "application/x-authorware-seg");
				HtmlWeb._mimeTypes.Add(".abc", "text/vnd.abc");
				HtmlWeb._mimeTypes.Add(".acgi", "text/html");
				HtmlWeb._mimeTypes.Add(".afl", "video/animaflex");
				HtmlWeb._mimeTypes.Add(".ai", "application/postscript");
				HtmlWeb._mimeTypes.Add(".aif", "audio/aiff");
				HtmlWeb._mimeTypes.Add(".aif", "audio/x-aiff");
				HtmlWeb._mimeTypes.Add(".aifc", "audio/aiff");
				HtmlWeb._mimeTypes.Add(".aifc", "audio/x-aiff");
				HtmlWeb._mimeTypes.Add(".aiff", "audio/aiff");
				HtmlWeb._mimeTypes.Add(".aiff", "audio/x-aiff");
				HtmlWeb._mimeTypes.Add(".aim", "application/x-aim");
				HtmlWeb._mimeTypes.Add(".aip", "text/x-audiosoft-intra");
				HtmlWeb._mimeTypes.Add(".ani", "application/x-navi-animation");
				HtmlWeb._mimeTypes.Add(".aos", "application/x-nokia-9000-communicator-add-on-software");
				HtmlWeb._mimeTypes.Add(".aps", "application/mime");
				HtmlWeb._mimeTypes.Add(".arc", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".arj", "application/arj");
				HtmlWeb._mimeTypes.Add(".arj", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".art", "image/x-jg");
				HtmlWeb._mimeTypes.Add(".asf", "video/x-ms-asf");
				HtmlWeb._mimeTypes.Add(".asm", "text/x-asm");
				HtmlWeb._mimeTypes.Add(".asp", "text/asp");
				HtmlWeb._mimeTypes.Add(".asx", "application/x-mplayer2");
				HtmlWeb._mimeTypes.Add(".asx", "video/x-ms-asf");
				HtmlWeb._mimeTypes.Add(".asx", "video/x-ms-asf-plugin");
				HtmlWeb._mimeTypes.Add(".au", "audio/basic");
				HtmlWeb._mimeTypes.Add(".au", "audio/x-au");
				HtmlWeb._mimeTypes.Add(".avi", "application/x-troff-msvideo");
				HtmlWeb._mimeTypes.Add(".avi", "video/avi");
				HtmlWeb._mimeTypes.Add(".avi", "video/msvideo");
				HtmlWeb._mimeTypes.Add(".avi", "video/x-msvideo");
				HtmlWeb._mimeTypes.Add(".avs", "video/avs-video");
				HtmlWeb._mimeTypes.Add(".bcpio", "application/x-bcpio");
				HtmlWeb._mimeTypes.Add(".bin", "application/mac-binary");
				HtmlWeb._mimeTypes.Add(".bin", "application/macbinary");
				HtmlWeb._mimeTypes.Add(".bin", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".bin", "application/x-binary");
				HtmlWeb._mimeTypes.Add(".bin", "application/x-macbinary");
				HtmlWeb._mimeTypes.Add(".bm", "image/bmp");
				HtmlWeb._mimeTypes.Add(".bmp", "image/bmp");
				HtmlWeb._mimeTypes.Add(".bmp", "image/x-windows-bmp");
				HtmlWeb._mimeTypes.Add(".boo", "application/book");
				HtmlWeb._mimeTypes.Add(".book", "application/book");
				HtmlWeb._mimeTypes.Add(".boz", "application/x-bzip2");
				HtmlWeb._mimeTypes.Add(".bsh", "application/x-bsh");
				HtmlWeb._mimeTypes.Add(".bz", "application/x-bzip");
				HtmlWeb._mimeTypes.Add(".bz2", "application/x-bzip2");
				HtmlWeb._mimeTypes.Add(".c", "text/plain");
				HtmlWeb._mimeTypes.Add(".c", "text/x-c");
				HtmlWeb._mimeTypes.Add(".c++", "text/plain");
				HtmlWeb._mimeTypes.Add(".cat", "application/vnd.ms-pki.seccat");
				HtmlWeb._mimeTypes.Add(".cc", "text/plain");
				HtmlWeb._mimeTypes.Add(".cc", "text/x-c");
				HtmlWeb._mimeTypes.Add(".ccad", "application/clariscad");
				HtmlWeb._mimeTypes.Add(".cco", "application/x-cocoa");
				HtmlWeb._mimeTypes.Add(".cdf", "application/cdf");
				HtmlWeb._mimeTypes.Add(".cdf", "application/x-cdf");
				HtmlWeb._mimeTypes.Add(".cdf", "application/x-netcdf");
				HtmlWeb._mimeTypes.Add(".cer", "application/pkix-cert");
				HtmlWeb._mimeTypes.Add(".cer", "application/x-x509-ca-cert");
				HtmlWeb._mimeTypes.Add(".cha", "application/x-chat");
				HtmlWeb._mimeTypes.Add(".chat", "application/x-chat");
				HtmlWeb._mimeTypes.Add(".class", "application/java");
				HtmlWeb._mimeTypes.Add(".class", "application/java-byte-code");
				HtmlWeb._mimeTypes.Add(".class", "application/x-java-class");
				HtmlWeb._mimeTypes.Add(".com", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".com", "text/plain");
				HtmlWeb._mimeTypes.Add(".conf", "text/plain");
				HtmlWeb._mimeTypes.Add(".cpio", "application/x-cpio");
				HtmlWeb._mimeTypes.Add(".cpp", "text/x-c");
				HtmlWeb._mimeTypes.Add(".cpt", "application/mac-compactpro");
				HtmlWeb._mimeTypes.Add(".cpt", "application/x-compactpro");
				HtmlWeb._mimeTypes.Add(".cpt", "application/x-cpt");
				HtmlWeb._mimeTypes.Add(".crl", "application/pkcs-crl");
				HtmlWeb._mimeTypes.Add(".crl", "application/pkix-crl");
				HtmlWeb._mimeTypes.Add(".crt", "application/pkix-cert");
				HtmlWeb._mimeTypes.Add(".crt", "application/x-x509-ca-cert");
				HtmlWeb._mimeTypes.Add(".crt", "application/x-x509-user-cert");
				HtmlWeb._mimeTypes.Add(".csh", "application/x-csh");
				HtmlWeb._mimeTypes.Add(".csh", "text/x-script.csh");
				HtmlWeb._mimeTypes.Add(".css", "application/x-pointplus");
				HtmlWeb._mimeTypes.Add(".css", "text/css");
				HtmlWeb._mimeTypes.Add(".cxx", "text/plain");
				HtmlWeb._mimeTypes.Add(".dcr", "application/x-director");
				HtmlWeb._mimeTypes.Add(".deepv", "application/x-deepv");
				HtmlWeb._mimeTypes.Add(".def", "text/plain");
				HtmlWeb._mimeTypes.Add(".der", "application/x-x509-ca-cert");
				HtmlWeb._mimeTypes.Add(".dif", "video/x-dv");
				HtmlWeb._mimeTypes.Add(".dir", "application/x-director");
				HtmlWeb._mimeTypes.Add(".dl", "video/dl");
				HtmlWeb._mimeTypes.Add(".dl", "video/x-dl");
				HtmlWeb._mimeTypes.Add(".doc", "application/msword");
				HtmlWeb._mimeTypes.Add(".dot", "application/msword");
				HtmlWeb._mimeTypes.Add(".dp", "application/commonground");
				HtmlWeb._mimeTypes.Add(".drw", "application/drafting");
				HtmlWeb._mimeTypes.Add(".dump", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".dv", "video/x-dv");
				HtmlWeb._mimeTypes.Add(".dvi", "application/x-dvi");
				HtmlWeb._mimeTypes.Add(".dwf", "model/vnd.dwf");
				HtmlWeb._mimeTypes.Add(".dwg", "application/acad");
				HtmlWeb._mimeTypes.Add(".dwg", "image/vnd.dwg");
				HtmlWeb._mimeTypes.Add(".dwg", "image/x-dwg");
				HtmlWeb._mimeTypes.Add(".dxf", "application/dxf");
				HtmlWeb._mimeTypes.Add(".dxf", "image/vnd.dwg");
				HtmlWeb._mimeTypes.Add(".dxf", "image/x-dwg");
				HtmlWeb._mimeTypes.Add(".dxr", "application/x-director");
				HtmlWeb._mimeTypes.Add(".el", "text/x-script.elisp");
				HtmlWeb._mimeTypes.Add(".elc", "application/x-bytecode.elisp");
				HtmlWeb._mimeTypes.Add(".elc", "application/x-elc");
				HtmlWeb._mimeTypes.Add(".env", "application/x-envoy");
				HtmlWeb._mimeTypes.Add(".eps", "application/postscript");
				HtmlWeb._mimeTypes.Add(".es", "application/x-esrehber");
				HtmlWeb._mimeTypes.Add(".etx", "text/x-setext");
				HtmlWeb._mimeTypes.Add(".evy", "application/envoy");
				HtmlWeb._mimeTypes.Add(".evy", "application/x-envoy");
				HtmlWeb._mimeTypes.Add(".exe", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".f", "text/plain");
				HtmlWeb._mimeTypes.Add(".f", "text/x-fortran");
				HtmlWeb._mimeTypes.Add(".f77", "text/x-fortran");
				HtmlWeb._mimeTypes.Add(".f90", "text/plain");
				HtmlWeb._mimeTypes.Add(".f90", "text/x-fortran");
				HtmlWeb._mimeTypes.Add(".fdf", "application/vnd.fdf");
				HtmlWeb._mimeTypes.Add(".fif", "application/fractals");
				HtmlWeb._mimeTypes.Add(".fif", "image/fif");
				HtmlWeb._mimeTypes.Add(".fli", "video/fli");
				HtmlWeb._mimeTypes.Add(".fli", "video/x-fli");
				HtmlWeb._mimeTypes.Add(".flo", "image/florian");
				HtmlWeb._mimeTypes.Add(".flx", "text/vnd.fmi.flexstor");
				HtmlWeb._mimeTypes.Add(".fmf", "video/x-atomic3d-feature");
				HtmlWeb._mimeTypes.Add(".for", "text/plain");
				HtmlWeb._mimeTypes.Add(".for", "text/x-fortran");
				HtmlWeb._mimeTypes.Add(".fpx", "image/vnd.fpx");
				HtmlWeb._mimeTypes.Add(".fpx", "image/vnd.net-fpx");
				HtmlWeb._mimeTypes.Add(".frl", "application/freeloader");
				HtmlWeb._mimeTypes.Add(".funk", "audio/make");
				HtmlWeb._mimeTypes.Add(".g", "text/plain");
				HtmlWeb._mimeTypes.Add(".g3", "image/g3fax");
				HtmlWeb._mimeTypes.Add(".gif", "image/gif");
				HtmlWeb._mimeTypes.Add(".gl", "video/gl");
				HtmlWeb._mimeTypes.Add(".gl", "video/x-gl");
				HtmlWeb._mimeTypes.Add(".gsd", "audio/x-gsm");
				HtmlWeb._mimeTypes.Add(".gsm", "audio/x-gsm");
				HtmlWeb._mimeTypes.Add(".gsp", "application/x-gsp");
				HtmlWeb._mimeTypes.Add(".gss", "application/x-gss");
				HtmlWeb._mimeTypes.Add(".gtar", "application/x-gtar");
				HtmlWeb._mimeTypes.Add(".gz", "application/x-compressed");
				HtmlWeb._mimeTypes.Add(".gz", "application/x-gzip");
				HtmlWeb._mimeTypes.Add(".gzip", "application/x-gzip");
				HtmlWeb._mimeTypes.Add(".gzip", "multipart/x-gzip");
				HtmlWeb._mimeTypes.Add(".h", "text/plain");
				HtmlWeb._mimeTypes.Add(".h", "text/x-h");
				HtmlWeb._mimeTypes.Add(".hdf", "application/x-hdf");
				HtmlWeb._mimeTypes.Add(".help", "application/x-helpfile");
				HtmlWeb._mimeTypes.Add(".hgl", "application/vnd.hp-hpgl");
				HtmlWeb._mimeTypes.Add(".hh", "text/plain");
				HtmlWeb._mimeTypes.Add(".hh", "text/x-h");
				HtmlWeb._mimeTypes.Add(".hlb", "text/x-script");
				HtmlWeb._mimeTypes.Add(".hlp", "application/hlp");
				HtmlWeb._mimeTypes.Add(".hlp", "application/x-helpfile");
				HtmlWeb._mimeTypes.Add(".hlp", "application/x-winhelp");
				HtmlWeb._mimeTypes.Add(".hpg", "application/vnd.hp-hpgl");
				HtmlWeb._mimeTypes.Add(".hpgl", "application/vnd.hp-hpgl");
				HtmlWeb._mimeTypes.Add(".hqx", "application/binhex");
				HtmlWeb._mimeTypes.Add(".hqx", "application/binhex4");
				HtmlWeb._mimeTypes.Add(".hqx", "application/mac-binhex");
				HtmlWeb._mimeTypes.Add(".hqx", "application/mac-binhex40");
				HtmlWeb._mimeTypes.Add(".hqx", "application/x-binhex40");
				HtmlWeb._mimeTypes.Add(".hqx", "application/x-mac-binhex40");
				HtmlWeb._mimeTypes.Add(".hta", "application/hta");
				HtmlWeb._mimeTypes.Add(".htc", "text/x-component");
				HtmlWeb._mimeTypes.Add(".htm", "text/html");
				HtmlWeb._mimeTypes.Add(".html", "text/html");
				HtmlWeb._mimeTypes.Add(".htmls", "text/html");
				HtmlWeb._mimeTypes.Add(".htt", "text/webviewhtml");
				HtmlWeb._mimeTypes.Add(".htx", "text/html");
				HtmlWeb._mimeTypes.Add(".ice", "x-conference/x-cooltalk");
				HtmlWeb._mimeTypes.Add(".ico", "image/x-icon");
				HtmlWeb._mimeTypes.Add(".idc", "text/plain");
				HtmlWeb._mimeTypes.Add(".ief", "image/ief");
				HtmlWeb._mimeTypes.Add(".iefs", "image/ief");
				HtmlWeb._mimeTypes.Add(".iges", "application/iges");
				HtmlWeb._mimeTypes.Add(".iges", "model/iges");
				HtmlWeb._mimeTypes.Add(".igs", "application/iges");
				HtmlWeb._mimeTypes.Add(".igs", "model/iges");
				HtmlWeb._mimeTypes.Add(".ima", "application/x-ima");
				HtmlWeb._mimeTypes.Add(".imap", "application/x-httpd-imap");
				HtmlWeb._mimeTypes.Add(".inf", "application/inf");
				HtmlWeb._mimeTypes.Add(".ins", "application/x-internett-signup");
				HtmlWeb._mimeTypes.Add(".ip", "application/x-ip2");
				HtmlWeb._mimeTypes.Add(".isu", "video/x-isvideo");
				HtmlWeb._mimeTypes.Add(".it", "audio/it");
				HtmlWeb._mimeTypes.Add(".iv", "application/x-inventor");
				HtmlWeb._mimeTypes.Add(".ivr", "i-world/i-vrml");
				HtmlWeb._mimeTypes.Add(".ivy", "application/x-livescreen");
				HtmlWeb._mimeTypes.Add(".jam", "audio/x-jam");
				HtmlWeb._mimeTypes.Add(".jav", "text/plain");
				HtmlWeb._mimeTypes.Add(".jav", "text/x-java-source");
				HtmlWeb._mimeTypes.Add(".java", "text/plain");
				HtmlWeb._mimeTypes.Add(".java", "text/x-java-source");
				HtmlWeb._mimeTypes.Add(".jcm", "application/x-java-commerce");
				HtmlWeb._mimeTypes.Add(".jfif", "image/jpeg");
				HtmlWeb._mimeTypes.Add(".jfif", "image/pjpeg");
				HtmlWeb._mimeTypes.Add(".jfif-tbnl", "image/jpeg");
				HtmlWeb._mimeTypes.Add(".jpe", "image/jpeg");
				HtmlWeb._mimeTypes.Add(".jpe", "image/pjpeg");
				HtmlWeb._mimeTypes.Add(".jpeg", "image/jpeg");
				HtmlWeb._mimeTypes.Add(".jpeg", "image/pjpeg");
				HtmlWeb._mimeTypes.Add(".jpg", "image/jpeg");
				HtmlWeb._mimeTypes.Add(".jpg", "image/pjpeg");
				HtmlWeb._mimeTypes.Add(".jps", "image/x-jps");
				HtmlWeb._mimeTypes.Add(".js", "application/x-javascript");
				HtmlWeb._mimeTypes.Add(".js", "application/javascript");
				HtmlWeb._mimeTypes.Add(".js", "application/ecmascript");
				HtmlWeb._mimeTypes.Add(".js", "text/javascript");
				HtmlWeb._mimeTypes.Add(".js", "text/ecmascript");
				HtmlWeb._mimeTypes.Add(".jut", "image/jutvision");
				HtmlWeb._mimeTypes.Add(".kar", "audio/midi");
				HtmlWeb._mimeTypes.Add(".kar", "music/x-karaoke");
				HtmlWeb._mimeTypes.Add(".ksh", "application/x-ksh");
				HtmlWeb._mimeTypes.Add(".ksh", "text/x-script.ksh");
				HtmlWeb._mimeTypes.Add(".la", "audio/nspaudio");
				HtmlWeb._mimeTypes.Add(".la", "audio/x-nspaudio");
				HtmlWeb._mimeTypes.Add(".lam", "audio/x-liveaudio");
				HtmlWeb._mimeTypes.Add(".latex", "application/x-latex");
				HtmlWeb._mimeTypes.Add(".lha", "application/lha");
				HtmlWeb._mimeTypes.Add(".lha", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".lha", "application/x-lha");
				HtmlWeb._mimeTypes.Add(".lhx", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".list", "text/plain");
				HtmlWeb._mimeTypes.Add(".lma", "audio/nspaudio");
				HtmlWeb._mimeTypes.Add(".lma", "audio/x-nspaudio");
				HtmlWeb._mimeTypes.Add(".log", "text/plain");
				HtmlWeb._mimeTypes.Add(".lsp", "application/x-lisp");
				HtmlWeb._mimeTypes.Add(".lsp", "text/x-script.lisp");
				HtmlWeb._mimeTypes.Add(".lst", "text/plain");
				HtmlWeb._mimeTypes.Add(".lsx", "text/x-la-asf");
				HtmlWeb._mimeTypes.Add(".ltx", "application/x-latex");
				HtmlWeb._mimeTypes.Add(".lzh", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".lzh", "application/x-lzh");
				HtmlWeb._mimeTypes.Add(".lzx", "application/lzx");
				HtmlWeb._mimeTypes.Add(".lzx", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".lzx", "application/x-lzx");
				HtmlWeb._mimeTypes.Add(".m", "text/plain");
				HtmlWeb._mimeTypes.Add(".m", "text/x-m");
				HtmlWeb._mimeTypes.Add(".m1v", "video/mpeg");
				HtmlWeb._mimeTypes.Add(".m2a", "audio/mpeg");
				HtmlWeb._mimeTypes.Add(".m2v", "video/mpeg");
				HtmlWeb._mimeTypes.Add(".m3u", "audio/x-mpequrl");
				HtmlWeb._mimeTypes.Add(".man", "application/x-troff-man");
				HtmlWeb._mimeTypes.Add(".map", "application/x-navimap");
				HtmlWeb._mimeTypes.Add(".mar", "text/plain");
				HtmlWeb._mimeTypes.Add(".mbd", "application/mbedlet");
				HtmlWeb._mimeTypes.Add(".mc$", "application/x-magic-cap-package-1.0");
				HtmlWeb._mimeTypes.Add(".mcd", "application/mcad");
				HtmlWeb._mimeTypes.Add(".mcd", "application/x-mathcad");
				HtmlWeb._mimeTypes.Add(".mcf", "image/vasa");
				HtmlWeb._mimeTypes.Add(".mcf", "text/mcf");
				HtmlWeb._mimeTypes.Add(".mcp", "application/netmc");
				HtmlWeb._mimeTypes.Add(".me", "application/x-troff-me");
				HtmlWeb._mimeTypes.Add(".mht", "message/rfc822");
				HtmlWeb._mimeTypes.Add(".mhtml", "message/rfc822");
				HtmlWeb._mimeTypes.Add(".mid", "application/x-midi");
				HtmlWeb._mimeTypes.Add(".mid", "audio/midi");
				HtmlWeb._mimeTypes.Add(".mid", "audio/x-mid");
				HtmlWeb._mimeTypes.Add(".mid", "audio/x-midi");
				HtmlWeb._mimeTypes.Add(".mid", "music/crescendo");
				HtmlWeb._mimeTypes.Add(".mid", "x-music/x-midi");
				HtmlWeb._mimeTypes.Add(".midi", "application/x-midi");
				HtmlWeb._mimeTypes.Add(".midi", "audio/midi");
				HtmlWeb._mimeTypes.Add(".midi", "audio/x-mid");
				HtmlWeb._mimeTypes.Add(".midi", "audio/x-midi");
				HtmlWeb._mimeTypes.Add(".midi", "music/crescendo");
				HtmlWeb._mimeTypes.Add(".midi", "x-music/x-midi");
				HtmlWeb._mimeTypes.Add(".mif", "application/x-frame");
				HtmlWeb._mimeTypes.Add(".mif", "application/x-mif");
				HtmlWeb._mimeTypes.Add(".mime", "message/rfc822");
				HtmlWeb._mimeTypes.Add(".mime", "www/mime");
				HtmlWeb._mimeTypes.Add(".mjf", "audio/x-vnd.audioexplosion.mjuicemediafile");
				HtmlWeb._mimeTypes.Add(".mjpg", "video/x-motion-jpeg");
				HtmlWeb._mimeTypes.Add(".mm", "application/base64");
				HtmlWeb._mimeTypes.Add(".mm", "application/x-meme");
				HtmlWeb._mimeTypes.Add(".mme", "application/base64");
				HtmlWeb._mimeTypes.Add(".mod", "audio/mod");
				HtmlWeb._mimeTypes.Add(".mod", "audio/x-mod");
				HtmlWeb._mimeTypes.Add(".moov", "video/quicktime");
				HtmlWeb._mimeTypes.Add(".mov", "video/quicktime");
				HtmlWeb._mimeTypes.Add(".movie", "video/x-sgi-movie");
				HtmlWeb._mimeTypes.Add(".mp2", "audio/mpeg");
				HtmlWeb._mimeTypes.Add(".mp2", "audio/x-mpeg");
				HtmlWeb._mimeTypes.Add(".mp2", "video/mpeg");
				HtmlWeb._mimeTypes.Add(".mp2", "video/x-mpeg");
				HtmlWeb._mimeTypes.Add(".mp2", "video/x-mpeq2a");
				HtmlWeb._mimeTypes.Add(".mp3", "audio/mpeg3");
				HtmlWeb._mimeTypes.Add(".mp3", "audio/x-mpeg-3");
				HtmlWeb._mimeTypes.Add(".mp3", "video/mpeg");
				HtmlWeb._mimeTypes.Add(".mp3", "video/x-mpeg");
				HtmlWeb._mimeTypes.Add(".mpa", "audio/mpeg");
				HtmlWeb._mimeTypes.Add(".mpa", "video/mpeg");
				HtmlWeb._mimeTypes.Add(".mpc", "application/x-project");
				HtmlWeb._mimeTypes.Add(".mpe", "video/mpeg");
				HtmlWeb._mimeTypes.Add(".mpeg", "video/mpeg");
				HtmlWeb._mimeTypes.Add(".mpg", "audio/mpeg");
				HtmlWeb._mimeTypes.Add(".mpg", "video/mpeg");
				HtmlWeb._mimeTypes.Add(".mpga", "audio/mpeg");
				HtmlWeb._mimeTypes.Add(".mpp", "application/vnd.ms-project");
				HtmlWeb._mimeTypes.Add(".mpt", "application/x-project");
				HtmlWeb._mimeTypes.Add(".mpv", "application/x-project");
				HtmlWeb._mimeTypes.Add(".mpx", "application/x-project");
				HtmlWeb._mimeTypes.Add(".mrc", "application/marc");
				HtmlWeb._mimeTypes.Add(".ms", "application/x-troff-ms");
				HtmlWeb._mimeTypes.Add(".mv", "video/x-sgi-movie");
				HtmlWeb._mimeTypes.Add(".my", "audio/make");
				HtmlWeb._mimeTypes.Add(".mzz", "application/x-vnd.audioexplosion.mzz");
				HtmlWeb._mimeTypes.Add(".nap", "image/naplps");
				HtmlWeb._mimeTypes.Add(".naplps", "image/naplps");
				HtmlWeb._mimeTypes.Add(".nc", "application/x-netcdf");
				HtmlWeb._mimeTypes.Add(".ncm", "application/vnd.nokia.configuration-message");
				HtmlWeb._mimeTypes.Add(".nif", "image/x-niff");
				HtmlWeb._mimeTypes.Add(".niff", "image/x-niff");
				HtmlWeb._mimeTypes.Add(".nix", "application/x-mix-transfer");
				HtmlWeb._mimeTypes.Add(".nsc", "application/x-conference");
				HtmlWeb._mimeTypes.Add(".nvd", "application/x-navidoc");
				HtmlWeb._mimeTypes.Add(".o", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".oda", "application/oda");
				HtmlWeb._mimeTypes.Add(".omc", "application/x-omc");
				HtmlWeb._mimeTypes.Add(".omcd", "application/x-omcdatamaker");
				HtmlWeb._mimeTypes.Add(".omcr", "application/x-omcregerator");
				HtmlWeb._mimeTypes.Add(".p", "text/x-pascal");
				HtmlWeb._mimeTypes.Add(".p10", "application/pkcs10");
				HtmlWeb._mimeTypes.Add(".p10", "application/x-pkcs10");
				HtmlWeb._mimeTypes.Add(".p12", "application/pkcs-12");
				HtmlWeb._mimeTypes.Add(".p12", "application/x-pkcs12");
				HtmlWeb._mimeTypes.Add(".p7a", "application/x-pkcs7-signature");
				HtmlWeb._mimeTypes.Add(".p7c", "application/pkcs7-mime");
				HtmlWeb._mimeTypes.Add(".p7c", "application/x-pkcs7-mime");
				HtmlWeb._mimeTypes.Add(".p7m", "application/pkcs7-mime");
				HtmlWeb._mimeTypes.Add(".p7m", "application/x-pkcs7-mime");
				HtmlWeb._mimeTypes.Add(".p7r", "application/x-pkcs7-certreqresp");
				HtmlWeb._mimeTypes.Add(".p7s", "application/pkcs7-signature");
				HtmlWeb._mimeTypes.Add(".part", "application/pro_eng");
				HtmlWeb._mimeTypes.Add(".pas", "text/pascal");
				HtmlWeb._mimeTypes.Add(".pbm", "image/x-portable-bitmap");
				HtmlWeb._mimeTypes.Add(".pcl", "application/vnd.hp-pcl");
				HtmlWeb._mimeTypes.Add(".pcl", "application/x-pcl");
				HtmlWeb._mimeTypes.Add(".pct", "image/x-pict");
				HtmlWeb._mimeTypes.Add(".pcx", "image/x-pcx");
				HtmlWeb._mimeTypes.Add(".pdb", "chemical/x-pdb");
				HtmlWeb._mimeTypes.Add(".pdf", "application/pdf");
				HtmlWeb._mimeTypes.Add(".pfunk", "audio/make");
				HtmlWeb._mimeTypes.Add(".pfunk", "audio/make.my.funk");
				HtmlWeb._mimeTypes.Add(".pgm", "image/x-portable-graymap");
				HtmlWeb._mimeTypes.Add(".pgm", "image/x-portable-greymap");
				HtmlWeb._mimeTypes.Add(".pic", "image/pict");
				HtmlWeb._mimeTypes.Add(".pict", "image/pict");
				HtmlWeb._mimeTypes.Add(".pkg", "application/x-newton-compatible-pkg");
				HtmlWeb._mimeTypes.Add(".pko", "application/vnd.ms-pki.pko");
				HtmlWeb._mimeTypes.Add(".pl", "text/plain");
				HtmlWeb._mimeTypes.Add(".pl", "text/x-script.perl");
				HtmlWeb._mimeTypes.Add(".plx", "application/x-pixclscript");
				HtmlWeb._mimeTypes.Add(".pm", "image/x-xpixmap");
				HtmlWeb._mimeTypes.Add(".pm", "text/x-script.perl-module");
				HtmlWeb._mimeTypes.Add(".pm4", "application/x-pagemaker");
				HtmlWeb._mimeTypes.Add(".pm5", "application/x-pagemaker");
				HtmlWeb._mimeTypes.Add(".png", "image/png");
				HtmlWeb._mimeTypes.Add(".pnm", "application/x-portable-anymap");
				HtmlWeb._mimeTypes.Add(".pnm", "image/x-portable-anymap");
				HtmlWeb._mimeTypes.Add(".pot", "application/mspowerpoint");
				HtmlWeb._mimeTypes.Add(".pot", "application/vnd.ms-powerpoint");
				HtmlWeb._mimeTypes.Add(".pov", "model/x-pov");
				HtmlWeb._mimeTypes.Add(".ppa", "application/vnd.ms-powerpoint");
				HtmlWeb._mimeTypes.Add(".ppm", "image/x-portable-pixmap");
				HtmlWeb._mimeTypes.Add(".pps", "application/mspowerpoint");
				HtmlWeb._mimeTypes.Add(".pps", "application/vnd.ms-powerpoint");
				HtmlWeb._mimeTypes.Add(".ppt", "application/mspowerpoint");
				HtmlWeb._mimeTypes.Add(".ppt", "application/powerpoint");
				HtmlWeb._mimeTypes.Add(".ppt", "application/vnd.ms-powerpoint");
				HtmlWeb._mimeTypes.Add(".ppt", "application/x-mspowerpoint");
				HtmlWeb._mimeTypes.Add(".ppz", "application/mspowerpoint");
				HtmlWeb._mimeTypes.Add(".pre", "application/x-freelance");
				HtmlWeb._mimeTypes.Add(".prt", "application/pro_eng");
				HtmlWeb._mimeTypes.Add(".ps", "application/postscript");
				HtmlWeb._mimeTypes.Add(".psd", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".pvu", "paleovu/x-pv");
				HtmlWeb._mimeTypes.Add(".pwz", "application/vnd.ms-powerpoint");
				HtmlWeb._mimeTypes.Add(".py", "text/x-script.phyton");
				HtmlWeb._mimeTypes.Add(".pyc", "applicaiton/x-bytecode.python");
				HtmlWeb._mimeTypes.Add(".qcp", "audio/vnd.qcelp");
				HtmlWeb._mimeTypes.Add(".qd3", "x-world/x-3dmf");
				HtmlWeb._mimeTypes.Add(".qd3d", "x-world/x-3dmf");
				HtmlWeb._mimeTypes.Add(".qif", "image/x-quicktime");
				HtmlWeb._mimeTypes.Add(".qt", "video/quicktime");
				HtmlWeb._mimeTypes.Add(".qtc", "video/x-qtc");
				HtmlWeb._mimeTypes.Add(".qti", "image/x-quicktime");
				HtmlWeb._mimeTypes.Add(".qtif", "image/x-quicktime");
				HtmlWeb._mimeTypes.Add(".ra", "audio/x-pn-realaudio");
				HtmlWeb._mimeTypes.Add(".ra", "audio/x-pn-realaudio-plugin");
				HtmlWeb._mimeTypes.Add(".ra", "audio/x-realaudio");
				HtmlWeb._mimeTypes.Add(".ram", "audio/x-pn-realaudio");
				HtmlWeb._mimeTypes.Add(".ras", "application/x-cmu-raster");
				HtmlWeb._mimeTypes.Add(".ras", "image/cmu-raster");
				HtmlWeb._mimeTypes.Add(".ras", "image/x-cmu-raster");
				HtmlWeb._mimeTypes.Add(".rast", "image/cmu-raster");
				HtmlWeb._mimeTypes.Add(".rexx", "text/x-script.rexx");
				HtmlWeb._mimeTypes.Add(".rf", "image/vnd.rn-realflash");
				HtmlWeb._mimeTypes.Add(".rgb", "image/x-rgb");
				HtmlWeb._mimeTypes.Add(".rm", "application/vnd.rn-realmedia");
				HtmlWeb._mimeTypes.Add(".rm", "audio/x-pn-realaudio");
				HtmlWeb._mimeTypes.Add(".rmi", "audio/mid");
				HtmlWeb._mimeTypes.Add(".rmm", "audio/x-pn-realaudio");
				HtmlWeb._mimeTypes.Add(".rmp", "audio/x-pn-realaudio");
				HtmlWeb._mimeTypes.Add(".rmp", "audio/x-pn-realaudio-plugin");
				HtmlWeb._mimeTypes.Add(".rng", "application/ringing-tones");
				HtmlWeb._mimeTypes.Add(".rng", "application/vnd.nokia.ringing-tone");
				HtmlWeb._mimeTypes.Add(".rnx", "application/vnd.rn-realplayer");
				HtmlWeb._mimeTypes.Add(".roff", "application/x-troff");
				HtmlWeb._mimeTypes.Add(".rp", "image/vnd.rn-realpix");
				HtmlWeb._mimeTypes.Add(".rpm", "audio/x-pn-realaudio-plugin");
				HtmlWeb._mimeTypes.Add(".rt", "text/richtext");
				HtmlWeb._mimeTypes.Add(".rt", "text/vnd.rn-realtext");
				HtmlWeb._mimeTypes.Add(".rtf", "application/rtf");
				HtmlWeb._mimeTypes.Add(".rtf", "application/x-rtf");
				HtmlWeb._mimeTypes.Add(".rtf", "text/richtext");
				HtmlWeb._mimeTypes.Add(".rtx", "application/rtf");
				HtmlWeb._mimeTypes.Add(".rtx", "text/richtext");
				HtmlWeb._mimeTypes.Add(".rv", "video/vnd.rn-realvideo");
				HtmlWeb._mimeTypes.Add(".s", "text/x-asm");
				HtmlWeb._mimeTypes.Add(".s3m", "audio/s3m");
				HtmlWeb._mimeTypes.Add(".saveme", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".sbk", "application/x-tbook");
				HtmlWeb._mimeTypes.Add(".scm", "application/x-lotusscreencam");
				HtmlWeb._mimeTypes.Add(".scm", "text/x-script.guile");
				HtmlWeb._mimeTypes.Add(".scm", "text/x-script.scheme");
				HtmlWeb._mimeTypes.Add(".scm", "video/x-scm");
				HtmlWeb._mimeTypes.Add(".sdml", "text/plain");
				HtmlWeb._mimeTypes.Add(".sdp", "application/sdp");
				HtmlWeb._mimeTypes.Add(".sdp", "application/x-sdp");
				HtmlWeb._mimeTypes.Add(".sdr", "application/sounder");
				HtmlWeb._mimeTypes.Add(".sea", "application/sea");
				HtmlWeb._mimeTypes.Add(".sea", "application/x-sea");
				HtmlWeb._mimeTypes.Add(".set", "application/set");
				HtmlWeb._mimeTypes.Add(".sgm", "text/sgml");
				HtmlWeb._mimeTypes.Add(".sgm", "text/x-sgml");
				HtmlWeb._mimeTypes.Add(".sgml", "text/sgml");
				HtmlWeb._mimeTypes.Add(".sgml", "text/x-sgml");
				HtmlWeb._mimeTypes.Add(".sh", "application/x-bsh");
				HtmlWeb._mimeTypes.Add(".sh", "application/x-sh");
				HtmlWeb._mimeTypes.Add(".sh", "application/x-shar");
				HtmlWeb._mimeTypes.Add(".sh", "text/x-script.sh");
				HtmlWeb._mimeTypes.Add(".shar", "application/x-bsh");
				HtmlWeb._mimeTypes.Add(".shar", "application/x-shar");
				HtmlWeb._mimeTypes.Add(".shtml", "text/html");
				HtmlWeb._mimeTypes.Add(".shtml", "text/x-server-parsed-html");
				HtmlWeb._mimeTypes.Add(".sid", "audio/x-psid");
				HtmlWeb._mimeTypes.Add(".sit", "application/x-sit");
				HtmlWeb._mimeTypes.Add(".sit", "application/x-stuffit");
				HtmlWeb._mimeTypes.Add(".skd", "application/x-koan");
				HtmlWeb._mimeTypes.Add(".skm", "application/x-koan");
				HtmlWeb._mimeTypes.Add(".skp", "application/x-koan");
				HtmlWeb._mimeTypes.Add(".skt", "application/x-koan");
				HtmlWeb._mimeTypes.Add(".sl", "application/x-seelogo");
				HtmlWeb._mimeTypes.Add(".smi", "application/smil");
				HtmlWeb._mimeTypes.Add(".smil", "application/smil");
				HtmlWeb._mimeTypes.Add(".snd", "audio/basic");
				HtmlWeb._mimeTypes.Add(".snd", "audio/x-adpcm");
				HtmlWeb._mimeTypes.Add(".sol", "application/solids");
				HtmlWeb._mimeTypes.Add(".spc", "application/x-pkcs7-certificates");
				HtmlWeb._mimeTypes.Add(".spc", "text/x-speech");
				HtmlWeb._mimeTypes.Add(".spl", "application/futuresplash");
				HtmlWeb._mimeTypes.Add(".spr", "application/x-sprite");
				HtmlWeb._mimeTypes.Add(".sprite", "application/x-sprite");
				HtmlWeb._mimeTypes.Add(".src", "application/x-wais-source");
				HtmlWeb._mimeTypes.Add(".ssi", "text/x-server-parsed-html");
				HtmlWeb._mimeTypes.Add(".ssm", "application/streamingmedia");
				HtmlWeb._mimeTypes.Add(".sst", "application/vnd.ms-pki.certstore");
				HtmlWeb._mimeTypes.Add(".step", "application/step");
				HtmlWeb._mimeTypes.Add(".stl", "application/sla");
				HtmlWeb._mimeTypes.Add(".stl", "application/vnd.ms-pki.stl");
				HtmlWeb._mimeTypes.Add(".stl", "application/x-navistyle");
				HtmlWeb._mimeTypes.Add(".stp", "application/step");
				HtmlWeb._mimeTypes.Add(".sv4cpio", "application/x-sv4cpio");
				HtmlWeb._mimeTypes.Add(".sv4crc", "application/x-sv4crc");
				HtmlWeb._mimeTypes.Add(".svf", "image/vnd.dwg");
				HtmlWeb._mimeTypes.Add(".svf", "image/x-dwg");
				HtmlWeb._mimeTypes.Add(".svr", "application/x-world");
				HtmlWeb._mimeTypes.Add(".svr", "x-world/x-svr");
				HtmlWeb._mimeTypes.Add(".swf", "application/x-shockwave-flash");
				HtmlWeb._mimeTypes.Add(".t", "application/x-troff");
				HtmlWeb._mimeTypes.Add(".talk", "text/x-speech");
				HtmlWeb._mimeTypes.Add(".tar", "application/x-tar");
				HtmlWeb._mimeTypes.Add(".tbk", "application/toolbook");
				HtmlWeb._mimeTypes.Add(".tbk", "application/x-tbook");
				HtmlWeb._mimeTypes.Add(".tcl", "application/x-tcl");
				HtmlWeb._mimeTypes.Add(".tcl", "text/x-script.tcl");
				HtmlWeb._mimeTypes.Add(".tcsh", "text/x-script.tcsh");
				HtmlWeb._mimeTypes.Add(".tex", "application/x-tex");
				HtmlWeb._mimeTypes.Add(".texi", "application/x-texinfo");
				HtmlWeb._mimeTypes.Add(".texinfo", "application/x-texinfo");
				HtmlWeb._mimeTypes.Add(".text", "application/plain");
				HtmlWeb._mimeTypes.Add(".text", "text/plain");
				HtmlWeb._mimeTypes.Add(".tgz", "application/gnutar");
				HtmlWeb._mimeTypes.Add(".tgz", "application/x-compressed");
				HtmlWeb._mimeTypes.Add(".tif", "image/tiff");
				HtmlWeb._mimeTypes.Add(".tif", "image/x-tiff");
				HtmlWeb._mimeTypes.Add(".tiff", "image/tiff");
				HtmlWeb._mimeTypes.Add(".tiff", "image/x-tiff");
				HtmlWeb._mimeTypes.Add(".tr", "application/x-troff");
				HtmlWeb._mimeTypes.Add(".tsi", "audio/tsp-audio");
				HtmlWeb._mimeTypes.Add(".tsp", "application/dsptype");
				HtmlWeb._mimeTypes.Add(".tsp", "audio/tsplayer");
				HtmlWeb._mimeTypes.Add(".tsv", "text/tab-separated-values");
				HtmlWeb._mimeTypes.Add(".turbot", "image/florian");
				HtmlWeb._mimeTypes.Add(".txt", "text/plain");
				HtmlWeb._mimeTypes.Add(".uil", "text/x-uil");
				HtmlWeb._mimeTypes.Add(".uni", "text/uri-list");
				HtmlWeb._mimeTypes.Add(".unis", "text/uri-list");
				HtmlWeb._mimeTypes.Add(".unv", "application/i-deas");
				HtmlWeb._mimeTypes.Add(".uri", "text/uri-list");
				HtmlWeb._mimeTypes.Add(".uris", "text/uri-list");
				HtmlWeb._mimeTypes.Add(".ustar", "application/x-ustar");
				HtmlWeb._mimeTypes.Add(".ustar", "multipart/x-ustar");
				HtmlWeb._mimeTypes.Add(".uu", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".uu", "text/x-uuencode");
				HtmlWeb._mimeTypes.Add(".uue", "text/x-uuencode");
				HtmlWeb._mimeTypes.Add(".vcd", "application/x-cdlink");
				HtmlWeb._mimeTypes.Add(".vcs", "text/x-vcalendar");
				HtmlWeb._mimeTypes.Add(".vda", "application/vda");
				HtmlWeb._mimeTypes.Add(".vdo", "video/vdo");
				HtmlWeb._mimeTypes.Add(".vew", "application/groupwise");
				HtmlWeb._mimeTypes.Add(".viv", "video/vivo");
				HtmlWeb._mimeTypes.Add(".viv", "video/vnd.vivo");
				HtmlWeb._mimeTypes.Add(".vivo", "video/vivo");
				HtmlWeb._mimeTypes.Add(".vivo", "video/vnd.vivo");
				HtmlWeb._mimeTypes.Add(".vmd", "application/vocaltec-media-desc");
				HtmlWeb._mimeTypes.Add(".vmf", "application/vocaltec-media-file");
				HtmlWeb._mimeTypes.Add(".voc", "audio/voc");
				HtmlWeb._mimeTypes.Add(".voc", "audio/x-voc");
				HtmlWeb._mimeTypes.Add(".vos", "video/vosaic");
				HtmlWeb._mimeTypes.Add(".vox", "audio/voxware");
				HtmlWeb._mimeTypes.Add(".vqe", "audio/x-twinvq-plugin");
				HtmlWeb._mimeTypes.Add(".vqf", "audio/x-twinvq");
				HtmlWeb._mimeTypes.Add(".vql", "audio/x-twinvq-plugin");
				HtmlWeb._mimeTypes.Add(".vrml", "application/x-vrml");
				HtmlWeb._mimeTypes.Add(".vrml", "model/vrml");
				HtmlWeb._mimeTypes.Add(".vrml", "x-world/x-vrml");
				HtmlWeb._mimeTypes.Add(".vrt", "x-world/x-vrt");
				HtmlWeb._mimeTypes.Add(".vsd", "application/x-visio");
				HtmlWeb._mimeTypes.Add(".vst", "application/x-visio");
				HtmlWeb._mimeTypes.Add(".vsw", "application/x-visio");
				HtmlWeb._mimeTypes.Add(".w60", "application/wordperfect6.0");
				HtmlWeb._mimeTypes.Add(".w61", "application/wordperfect6.1");
				HtmlWeb._mimeTypes.Add(".w6w", "application/msword");
				HtmlWeb._mimeTypes.Add(".wav", "audio/wav");
				HtmlWeb._mimeTypes.Add(".wav", "audio/x-wav");
				HtmlWeb._mimeTypes.Add(".wb1", "application/x-qpro");
				HtmlWeb._mimeTypes.Add(".wbmp", "image/vnd.wap.wbmp");
				HtmlWeb._mimeTypes.Add(".web", "application/vnd.xara");
				HtmlWeb._mimeTypes.Add(".wiz", "application/msword");
				HtmlWeb._mimeTypes.Add(".wk1", "application/x-123");
				HtmlWeb._mimeTypes.Add(".wmf", "windows/metafile");
				HtmlWeb._mimeTypes.Add(".wml", "text/vnd.wap.wml");
				HtmlWeb._mimeTypes.Add(".wmlc", "application/vnd.wap.wmlc");
				HtmlWeb._mimeTypes.Add(".wmls", "text/vnd.wap.wmlscript");
				HtmlWeb._mimeTypes.Add(".wmlsc", "application/vnd.wap.wmlscriptc");
				HtmlWeb._mimeTypes.Add(".word", "application/msword");
				HtmlWeb._mimeTypes.Add(".wp", "application/wordperfect");
				HtmlWeb._mimeTypes.Add(".wp5", "application/wordperfect");
				HtmlWeb._mimeTypes.Add(".wp5", "application/wordperfect6.0");
				HtmlWeb._mimeTypes.Add(".wp6", "application/wordperfect");
				HtmlWeb._mimeTypes.Add(".wpd", "application/wordperfect");
				HtmlWeb._mimeTypes.Add(".wpd", "application/x-wpwin");
				HtmlWeb._mimeTypes.Add(".wq1", "application/x-lotus");
				HtmlWeb._mimeTypes.Add(".wri", "application/mswrite");
				HtmlWeb._mimeTypes.Add(".wri", "application/x-wri");
				HtmlWeb._mimeTypes.Add(".wrl", "application/x-world");
				HtmlWeb._mimeTypes.Add(".wrl", "model/vrml");
				HtmlWeb._mimeTypes.Add(".wrl", "x-world/x-vrml");
				HtmlWeb._mimeTypes.Add(".wrz", "model/vrml");
				HtmlWeb._mimeTypes.Add(".wrz", "x-world/x-vrml");
				HtmlWeb._mimeTypes.Add(".wsc", "text/scriplet");
				HtmlWeb._mimeTypes.Add(".wsrc", "application/x-wais-source");
				HtmlWeb._mimeTypes.Add(".wtk", "application/x-wintalk");
				HtmlWeb._mimeTypes.Add(".xbm", "image/x-xbitmap");
				HtmlWeb._mimeTypes.Add(".xbm", "image/x-xbm");
				HtmlWeb._mimeTypes.Add(".xbm", "image/xbm");
				HtmlWeb._mimeTypes.Add(".xdr", "video/x-amt-demorun");
				HtmlWeb._mimeTypes.Add(".xgz", "xgl/drawing");
				HtmlWeb._mimeTypes.Add(".xif", "image/vnd.xiff");
				HtmlWeb._mimeTypes.Add(".xl", "application/excel");
				HtmlWeb._mimeTypes.Add(".xla", "application/excel");
				HtmlWeb._mimeTypes.Add(".xla", "application/x-excel");
				HtmlWeb._mimeTypes.Add(".xla", "application/x-msexcel");
				HtmlWeb._mimeTypes.Add(".xlb", "application/excel");
				HtmlWeb._mimeTypes.Add(".xlb", "application/vnd.ms-excel");
				HtmlWeb._mimeTypes.Add(".xlb", "application/x-excel");
				HtmlWeb._mimeTypes.Add(".xlc", "application/excel");
				HtmlWeb._mimeTypes.Add(".xlc", "application/vnd.ms-excel");
				HtmlWeb._mimeTypes.Add(".xlc", "application/x-excel");
				HtmlWeb._mimeTypes.Add(".xld", "application/excel");
				HtmlWeb._mimeTypes.Add(".xld", "application/x-excel");
				HtmlWeb._mimeTypes.Add(".xlk", "application/excel");
				HtmlWeb._mimeTypes.Add(".xlk", "application/x-excel");
				HtmlWeb._mimeTypes.Add(".xll", "application/excel");
				HtmlWeb._mimeTypes.Add(".xll", "application/vnd.ms-excel");
				HtmlWeb._mimeTypes.Add(".xll", "application/x-excel");
				HtmlWeb._mimeTypes.Add(".xlm", "application/excel");
				HtmlWeb._mimeTypes.Add(".xlm", "application/vnd.ms-excel");
				HtmlWeb._mimeTypes.Add(".xlm", "application/x-excel");
				HtmlWeb._mimeTypes.Add(".xls", "application/excel");
				HtmlWeb._mimeTypes.Add(".xls", "application/vnd.ms-excel");
				HtmlWeb._mimeTypes.Add(".xls", "application/x-excel");
				HtmlWeb._mimeTypes.Add(".xls", "application/x-msexcel");
				HtmlWeb._mimeTypes.Add(".xlt", "application/excel");
				HtmlWeb._mimeTypes.Add(".xlt", "application/x-excel");
				HtmlWeb._mimeTypes.Add(".xlv", "application/excel");
				HtmlWeb._mimeTypes.Add(".xlv", "application/x-excel");
				HtmlWeb._mimeTypes.Add(".xlw", "application/excel");
				HtmlWeb._mimeTypes.Add(".xlw", "application/vnd.ms-excel");
				HtmlWeb._mimeTypes.Add(".xlw", "application/x-excel");
				HtmlWeb._mimeTypes.Add(".xlw", "application/x-msexcel");
				HtmlWeb._mimeTypes.Add(".xm", "audio/xm");
				HtmlWeb._mimeTypes.Add(".xml", "application/xml");
				HtmlWeb._mimeTypes.Add(".xml", "text/xml");
				HtmlWeb._mimeTypes.Add(".xmz", "xgl/movie");
				HtmlWeb._mimeTypes.Add(".xpix", "application/x-vnd.ls-xpix");
				HtmlWeb._mimeTypes.Add(".xpm", "image/x-xpixmap");
				HtmlWeb._mimeTypes.Add(".xpm", "image/xpm");
				HtmlWeb._mimeTypes.Add(".x-png", "image/png");
				HtmlWeb._mimeTypes.Add(".xsr", "video/x-amt-showrun");
				HtmlWeb._mimeTypes.Add(".xwd", "image/x-xwd");
				HtmlWeb._mimeTypes.Add(".xwd", "image/x-xwindowdump");
				HtmlWeb._mimeTypes.Add(".xyz", "chemical/x-pdb");
				HtmlWeb._mimeTypes.Add(".z", "application/x-compress");
				HtmlWeb._mimeTypes.Add(".z", "application/x-compressed");
				HtmlWeb._mimeTypes.Add(".zip", "application/x-compressed");
				HtmlWeb._mimeTypes.Add(".zip", "application/x-zip-compressed");
				HtmlWeb._mimeTypes.Add(".zip", "application/zip");
				HtmlWeb._mimeTypes.Add(".zip", "multipart/x-zip");
				HtmlWeb._mimeTypes.Add(".zoo", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".zsh", "text/x-script.zsh");
				return HtmlWeb._mimeTypes;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600015F RID: 351 RVA: 0x0000CB6D File Offset: 0x0000AD6D
		// (set) Token: 0x06000160 RID: 352 RVA: 0x0000CB75 File Offset: 0x0000AD75
		public bool AutoDetectEncoding
		{
			get
			{
				return this._autoDetectEncoding;
			}
			set
			{
				this._autoDetectEncoding = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000161 RID: 353 RVA: 0x0000CB7E File Offset: 0x0000AD7E
		// (set) Token: 0x06000162 RID: 354 RVA: 0x0000CB86 File Offset: 0x0000AD86
		public bool CacheOnly
		{
			get
			{
				return this._cacheOnly;
			}
			set
			{
				if (value && !this.UsingCache)
				{
					throw new HtmlWebException("Cache is not enabled. Set UsingCache to true first.");
				}
				this._cacheOnly = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000163 RID: 355 RVA: 0x0000CBA5 File Offset: 0x0000ADA5
		// (set) Token: 0x06000164 RID: 356 RVA: 0x0000CBAD File Offset: 0x0000ADAD
		public string CachePath
		{
			get
			{
				return this._cachePath;
			}
			set
			{
				this._cachePath = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000165 RID: 357 RVA: 0x0000CBB6 File Offset: 0x0000ADB6
		public bool FromCache
		{
			get
			{
				return this._fromCache;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000166 RID: 358 RVA: 0x0000CBBE File Offset: 0x0000ADBE
		public int RequestDuration
		{
			get
			{
				return this._requestDuration;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000167 RID: 359 RVA: 0x0000CBC6 File Offset: 0x0000ADC6
		public Uri ResponseUri
		{
			get
			{
				return this._responseUri;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000168 RID: 360 RVA: 0x0000CBCE File Offset: 0x0000ADCE
		public HttpStatusCode StatusCode
		{
			get
			{
				return this._statusCode;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000169 RID: 361 RVA: 0x0000CBD6 File Offset: 0x0000ADD6
		// (set) Token: 0x0600016A RID: 362 RVA: 0x0000CBDE File Offset: 0x0000ADDE
		public int StreamBufferSize
		{
			get
			{
				return this._streamBufferSize;
			}
			set
			{
				if (this._streamBufferSize <= 0)
				{
					throw new ArgumentException("Size must be greater than zero.");
				}
				this._streamBufferSize = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600016B RID: 363 RVA: 0x0000CBFB File Offset: 0x0000ADFB
		// (set) Token: 0x0600016C RID: 364 RVA: 0x0000CC03 File Offset: 0x0000AE03
		public bool UseCookies
		{
			get
			{
				return this._useCookies;
			}
			set
			{
				this._useCookies = value;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600016D RID: 365 RVA: 0x0000CC0C File Offset: 0x0000AE0C
		// (set) Token: 0x0600016E RID: 366 RVA: 0x0000CC14 File Offset: 0x0000AE14
		public string UserAgent
		{
			get
			{
				return this._userAgent;
			}
			set
			{
				this._userAgent = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600016F RID: 367 RVA: 0x0000CC1D File Offset: 0x0000AE1D
		// (set) Token: 0x06000170 RID: 368 RVA: 0x0000CC2F File Offset: 0x0000AE2F
		public bool UsingCache
		{
			get
			{
				return this._cachePath != null && this._usingCache;
			}
			set
			{
				if (value && this._cachePath == null)
				{
					throw new HtmlWebException("You need to define a CachePath first.");
				}
				this._usingCache = value;
			}
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000CC50 File Offset: 0x0000AE50
		public static string GetContentTypeForExtension(string extension, string def)
		{
			if (string.IsNullOrEmpty(extension))
			{
				return def;
			}
			string result = "";
			if (!SecurityManager.IsGranted(new RegistryPermission(PermissionState.Unrestricted)))
			{
				if (HtmlWeb.MimeTypes.ContainsKey(extension))
				{
					result = HtmlWeb.MimeTypes[extension];
				}
				else
				{
					result = def;
				}
			}
			if (!SecurityManager.IsGranted(new DnsPermission(PermissionState.Unrestricted)))
			{
				try
				{
					RegistryKey registryKey = Registry.ClassesRoot;
					registryKey = registryKey.OpenSubKey(extension, false);
					if (registryKey != null)
					{
						result = (string)registryKey.GetValue("", def);
					}
				}
				catch (Exception)
				{
					result = def;
				}
			}
			return result;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000CCE0 File Offset: 0x0000AEE0
		public static string GetExtensionForContentType(string contentType, string def)
		{
			if (string.IsNullOrEmpty(contentType))
			{
				return def;
			}
			string result = "";
			if (!SecurityManager.IsGranted(new RegistryPermission(PermissionState.Unrestricted)))
			{
				if (HtmlWeb.MimeTypes.ContainsValue(contentType))
				{
					foreach (KeyValuePair<string, string> keyValuePair in HtmlWeb.MimeTypes)
					{
						if (keyValuePair.Value == contentType)
						{
							return keyValuePair.Value;
						}
					}
					return def;
				}
				return def;
			}
			if (SecurityManager.IsGranted(new RegistryPermission(PermissionState.Unrestricted)))
			{
				try
				{
					RegistryKey registryKey = Registry.ClassesRoot;
					registryKey = registryKey.OpenSubKey("MIME\\Database\\Content Type\\" + contentType, false);
					if (registryKey != null)
					{
						result = (string)registryKey.GetValue("Extension", def);
					}
				}
				catch (Exception)
				{
					result = def;
				}
			}
			return result;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000CDC4 File Offset: 0x0000AFC4
		public object CreateInstance(string url, Type type)
		{
			return this.CreateInstance(url, null, null, type);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000CDD0 File Offset: 0x0000AFD0
		public object CreateInstance(string htmlUrl, string xsltUrl, XsltArgumentList xsltArgs, Type type)
		{
			return this.CreateInstance(htmlUrl, xsltUrl, xsltArgs, type, null);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000CDE0 File Offset: 0x0000AFE0
		public object CreateInstance(string htmlUrl, string xsltUrl, XsltArgumentList xsltArgs, Type type, string xmlPath)
		{
			StringWriter stringWriter = new StringWriter();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
			if (xsltUrl == null)
			{
				this.LoadHtmlAsXml(htmlUrl, xmlTextWriter);
			}
			else if (xmlPath == null)
			{
				this.LoadHtmlAsXml(htmlUrl, xsltUrl, xsltArgs, xmlTextWriter);
			}
			else
			{
				this.LoadHtmlAsXml(htmlUrl, xsltUrl, xsltArgs, xmlTextWriter, xmlPath);
			}
			xmlTextWriter.Flush();
			StringReader input = new StringReader(stringWriter.ToString());
			XmlTextReader xmlReader = new XmlTextReader(input);
			XmlSerializer xmlSerializer = new XmlSerializer(type);
			object result;
			try
			{
				result = xmlSerializer.Deserialize(xmlReader);
			}
			catch (InvalidOperationException arg)
			{
				throw new Exception(arg + ", --- xml:" + stringWriter);
			}
			return result;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000CE78 File Offset: 0x0000B078
		public void Get(string url, string path)
		{
			this.Get(url, path, "GET");
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000CE87 File Offset: 0x0000B087
		public void Get(string url, string path, WebProxy proxy, NetworkCredential credentials)
		{
			this.Get(url, path, proxy, credentials, "GET");
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000CE9C File Offset: 0x0000B09C
		public void Get(string url, string path, string method)
		{
			Uri uri = new Uri(url);
			if (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
			{
				this.Get(uri, method, path, null, null, null);
				return;
			}
			throw new HtmlWebException("Unsupported uri scheme: '" + uri.Scheme + "'.");
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000CEFC File Offset: 0x0000B0FC
		public void Get(string url, string path, WebProxy proxy, NetworkCredential credentials, string method)
		{
			Uri uri = new Uri(url);
			if (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
			{
				this.Get(uri, method, path, null, proxy, credentials);
				return;
			}
			throw new HtmlWebException("Unsupported uri scheme: '" + uri.Scheme + "'.");
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000CF60 File Offset: 0x0000B160
		public string GetCachePath(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (!this.UsingCache)
			{
				throw new HtmlWebException("Cache is not enabled. Set UsingCache to true first.");
			}
			string result;
			if (uri.AbsolutePath == "/")
			{
				result = Path.Combine(this._cachePath, ".htm");
			}
			else
			{
				result = Path.Combine(this._cachePath, (uri.Host + uri.AbsolutePath).Replace('/', '\\'));
			}
			return result;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000CFE0 File Offset: 0x0000B1E0
		public HtmlDocument Load(string url)
		{
			return this.Load(url, "GET");
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000CFF0 File Offset: 0x0000B1F0
		public HtmlDocument Load(string url, string proxyHost, int proxyPort, string userId, string password)
		{
			WebProxy webProxy = new WebProxy(proxyHost, proxyPort);
			webProxy.BypassProxyOnLocal = true;
			NetworkCredential networkCredential = null;
			if (userId != null && password != null)
			{
				networkCredential = new NetworkCredential(userId, password);
				CredentialCache credentialCache = new CredentialCache();
				credentialCache.Add(webProxy.Address, "Basic", networkCredential);
				credentialCache.Add(webProxy.Address, "Digest", networkCredential);
			}
			return this.Load(url, "GET", webProxy, networkCredential);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000D058 File Offset: 0x0000B258
		public HtmlDocument Load(string url, string method)
		{
			Uri uri = new Uri(url);
			HtmlDocument htmlDocument;
			if (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
			{
				htmlDocument = this.LoadUrl(uri, method, null, null);
			}
			else
			{
				if (!(uri.Scheme == Uri.UriSchemeFile))
				{
					throw new HtmlWebException("Unsupported uri scheme: '" + uri.Scheme + "'.");
				}
				htmlDocument = new HtmlDocument();
				htmlDocument.OptionAutoCloseOnEnd = false;
				htmlDocument.OptionAutoCloseOnEnd = true;
				htmlDocument.DetectEncodingAndLoad(url, this._autoDetectEncoding);
			}
			if (this.PreHandleDocument != null)
			{
				this.PreHandleDocument(htmlDocument);
			}
			return htmlDocument;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000D104 File Offset: 0x0000B304
		public HtmlDocument Load(string url, string method, WebProxy proxy, NetworkCredential credentials)
		{
			Uri uri = new Uri(url);
			HtmlDocument htmlDocument;
			if (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
			{
				htmlDocument = this.LoadUrl(uri, method, proxy, credentials);
			}
			else
			{
				if (!(uri.Scheme == Uri.UriSchemeFile))
				{
					throw new HtmlWebException("Unsupported uri scheme: '" + uri.Scheme + "'.");
				}
				htmlDocument = new HtmlDocument();
				htmlDocument.OptionAutoCloseOnEnd = false;
				htmlDocument.OptionAutoCloseOnEnd = true;
				htmlDocument.DetectEncodingAndLoad(url, this._autoDetectEncoding);
			}
			if (this.PreHandleDocument != null)
			{
				this.PreHandleDocument(htmlDocument);
			}
			return htmlDocument;
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000D1B0 File Offset: 0x0000B3B0
		public void LoadHtmlAsXml(string htmlUrl, XmlTextWriter writer)
		{
			HtmlDocument htmlDocument = this.Load(htmlUrl);
			htmlDocument.Save(writer);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000D1CC File Offset: 0x0000B3CC
		public void LoadHtmlAsXml(string htmlUrl, string xsltUrl, XsltArgumentList xsltArgs, XmlTextWriter writer)
		{
			this.LoadHtmlAsXml(htmlUrl, xsltUrl, xsltArgs, writer, null);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000D1DC File Offset: 0x0000B3DC
		public void LoadHtmlAsXml(string htmlUrl, string xsltUrl, XsltArgumentList xsltArgs, XmlTextWriter writer, string xmlPath)
		{
			if (htmlUrl == null)
			{
				throw new ArgumentNullException("htmlUrl");
			}
			HtmlDocument htmlDocument = this.Load(htmlUrl);
			if (xmlPath != null)
			{
				XmlTextWriter xmlTextWriter = new XmlTextWriter(xmlPath, htmlDocument.Encoding);
				htmlDocument.Save(xmlTextWriter);
				xmlTextWriter.Close();
			}
			if (xsltArgs == null)
			{
				xsltArgs = new XsltArgumentList();
			}
			xsltArgs.AddParam("url", "", htmlUrl);
			xsltArgs.AddParam("requestDuration", "", this.RequestDuration);
			xsltArgs.AddParam("fromCache", "", this.FromCache);
			XslCompiledTransform xslCompiledTransform = new XslCompiledTransform();
			xslCompiledTransform.Load(xsltUrl);
			xslCompiledTransform.Transform(htmlDocument, xsltArgs, writer);
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0000D288 File Offset: 0x0000B488
		private static void FilePreparePath(string target)
		{
			if (File.Exists(target))
			{
				FileAttributes attributes = File.GetAttributes(target);
				File.SetAttributes(target, attributes & ~FileAttributes.ReadOnly);
				return;
			}
			string directoryName = Path.GetDirectoryName(target);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000D2C5 File Offset: 0x0000B4C5
		private static DateTime RemoveMilliseconds(DateTime t)
		{
			return new DateTime(t.Year, t.Month, t.Day, t.Hour, t.Minute, t.Second, 0);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0000D2F8 File Offset: 0x0000B4F8
		private static long SaveStream(Stream stream, string path, DateTime touchDate, int streamBufferSize)
		{
			HtmlWeb.FilePreparePath(path);
			FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write);
			BinaryReader binaryReader = null;
			BinaryWriter binaryWriter = null;
			long num = 0L;
			try
			{
				binaryReader = new BinaryReader(stream);
				binaryWriter = new BinaryWriter(fileStream);
				byte[] array;
				do
				{
					array = binaryReader.ReadBytes(streamBufferSize);
					num += (long)array.Length;
					if (array.Length > 0)
					{
						binaryWriter.Write(array);
					}
				}
				while (array.Length > 0);
			}
			finally
			{
				if (binaryReader != null)
				{
					binaryReader.Close();
				}
				if (binaryWriter != null)
				{
					binaryWriter.Flush();
					binaryWriter.Close();
				}
				if (fileStream != null)
				{
					fileStream.Close();
				}
			}
			File.SetLastWriteTime(path, touchDate);
			return num;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000D38C File Offset: 0x0000B58C
		private HttpStatusCode Get(Uri uri, string method, string path, HtmlDocument doc, IWebProxy proxy, ICredentials creds)
		{
			string text = null;
			bool flag = false;
			HttpWebRequest httpWebRequest = WebRequest.Create(uri) as HttpWebRequest;
			httpWebRequest.Method = method;
			httpWebRequest.UserAgent = this.UserAgent;
			if (proxy != null)
			{
				if (creds != null)
				{
					proxy.Credentials = creds;
					httpWebRequest.Credentials = creds;
				}
				else
				{
					proxy.Credentials = CredentialCache.DefaultCredentials;
					httpWebRequest.Credentials = CredentialCache.DefaultCredentials;
				}
				httpWebRequest.Proxy = proxy;
			}
			this._fromCache = false;
			this._requestDuration = 0;
			int tickCount = Environment.TickCount;
			if (this.UsingCache)
			{
				text = this.GetCachePath(httpWebRequest.RequestUri);
				if (File.Exists(text))
				{
					httpWebRequest.IfModifiedSince = File.GetLastAccessTime(text);
					flag = true;
				}
			}
			if (this._cacheOnly)
			{
				if (!File.Exists(text))
				{
					throw new HtmlWebException("File was not found at cache path: '" + text + "'");
				}
				if (path != null)
				{
					IOLibrary.CopyAlways(text, path);
					if (text != null)
					{
						File.SetLastWriteTime(path, File.GetLastWriteTime(text));
					}
				}
				this._fromCache = true;
				return HttpStatusCode.NotModified;
			}
			else
			{
				if (this._useCookies)
				{
					httpWebRequest.CookieContainer = new CookieContainer();
				}
				if (this.PreRequest != null && !this.PreRequest(httpWebRequest))
				{
					return HttpStatusCode.ResetContent;
				}
				HttpWebResponse httpWebResponse;
				try
				{
					httpWebResponse = (httpWebRequest.GetResponse() as HttpWebResponse);
				}
				catch (WebException ex)
				{
					this._requestDuration = Environment.TickCount - tickCount;
					httpWebResponse = (HttpWebResponse)ex.Response;
					if (httpWebResponse == null)
					{
						if (flag)
						{
							if (path != null)
							{
								IOLibrary.CopyAlways(text, path);
								File.SetLastWriteTime(path, File.GetLastWriteTime(text));
							}
							return HttpStatusCode.NotModified;
						}
						throw;
					}
				}
				catch (Exception)
				{
					this._requestDuration = Environment.TickCount - tickCount;
					throw;
				}
				if (this.PostResponse != null)
				{
					this.PostResponse(httpWebRequest, httpWebResponse);
				}
				this._requestDuration = Environment.TickCount - tickCount;
				this._responseUri = httpWebResponse.ResponseUri;
				bool flag2 = this.IsHtmlContent(httpWebResponse.ContentType);
				Encoding encoding = (!string.IsNullOrEmpty(httpWebResponse.ContentEncoding)) ? Encoding.GetEncoding(httpWebResponse.ContentEncoding) : null;
				if (httpWebResponse.StatusCode != HttpStatusCode.NotModified)
				{
					Stream responseStream = httpWebResponse.GetResponseStream();
					if (responseStream != null)
					{
						if (this.UsingCache)
						{
							HtmlWeb.SaveStream(responseStream, text, HtmlWeb.RemoveMilliseconds(httpWebResponse.LastModified), this._streamBufferSize);
							this.SaveCacheHeaders(httpWebRequest.RequestUri, httpWebResponse);
							if (path != null)
							{
								IOLibrary.CopyAlways(text, path);
								File.SetLastWriteTime(path, File.GetLastWriteTime(text));
							}
						}
						else if (doc != null && flag2)
						{
							if (encoding != null)
							{
								doc.Load(responseStream, encoding);
							}
							else
							{
								doc.Load(responseStream, true);
							}
						}
						httpWebResponse.Close();
					}
					return httpWebResponse.StatusCode;
				}
				if (this.UsingCache)
				{
					this._fromCache = true;
					if (path != null)
					{
						IOLibrary.CopyAlways(text, path);
						File.SetLastWriteTime(path, File.GetLastWriteTime(text));
					}
					return httpWebResponse.StatusCode;
				}
				throw new HtmlWebException("Server has send a NotModifed code, without cache enabled.");
			}
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0000D664 File Offset: 0x0000B864
		private string GetCacheHeader(Uri requestUri, string name, string def)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(this.GetCacheHeadersPath(requestUri));
			XmlNode xmlNode = xmlDocument.SelectSingleNode("//h[translate(@n, 'abcdefghijklmnopqrstuvwxyz','ABCDEFGHIJKLMNOPQRSTUVWXYZ')='" + name.ToUpper() + "']");
			if (xmlNode == null)
			{
				return def;
			}
			return xmlNode.Attributes[name].Value;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0000D6B6 File Offset: 0x0000B8B6
		private string GetCacheHeadersPath(Uri uri)
		{
			return this.GetCachePath(uri) + ".h.xml";
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0000D6CC File Offset: 0x0000B8CC
		private bool IsCacheHtmlContent(string path)
		{
			string contentTypeForExtension = HtmlWeb.GetContentTypeForExtension(Path.GetExtension(path), null);
			return this.IsHtmlContent(contentTypeForExtension);
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0000D6ED File Offset: 0x0000B8ED
		private bool IsHtmlContent(string contentType)
		{
			return contentType.ToLower().StartsWith("text/html");
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000D700 File Offset: 0x0000B900
		private HtmlDocument LoadUrl(Uri uri, string method, WebProxy proxy, NetworkCredential creds)
		{
			HtmlDocument htmlDocument = new HtmlDocument();
			htmlDocument.OptionAutoCloseOnEnd = false;
			htmlDocument.OptionFixNestedTags = true;
			this._statusCode = this.Get(uri, method, null, htmlDocument, proxy, creds);
			if (this._statusCode == HttpStatusCode.NotModified)
			{
				htmlDocument.DetectEncodingAndLoad(this.GetCachePath(uri));
			}
			return htmlDocument;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0000D750 File Offset: 0x0000B950
		private void SaveCacheHeaders(Uri requestUri, HttpWebResponse resp)
		{
			string cacheHeadersPath = this.GetCacheHeadersPath(requestUri);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml("<c></c>");
			XmlNode firstChild = xmlDocument.FirstChild;
			foreach (object obj in resp.Headers)
			{
				string text = (string)obj;
				XmlNode xmlNode = xmlDocument.CreateElement("h");
				XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("n");
				xmlAttribute.Value = text;
				xmlNode.Attributes.Append(xmlAttribute);
				xmlAttribute = xmlDocument.CreateAttribute("v");
				xmlAttribute.Value = resp.Headers[text];
				xmlNode.Attributes.Append(xmlAttribute);
				firstChild.AppendChild(xmlNode);
			}
			xmlDocument.Save(cacheHeadersPath);
		}

		// Token: 0x04000098 RID: 152
		private bool _autoDetectEncoding = true;

		// Token: 0x04000099 RID: 153
		private bool _cacheOnly;

		// Token: 0x0400009A RID: 154
		private string _cachePath;

		// Token: 0x0400009B RID: 155
		private bool _fromCache;

		// Token: 0x0400009C RID: 156
		private int _requestDuration;

		// Token: 0x0400009D RID: 157
		private Uri _responseUri;

		// Token: 0x0400009E RID: 158
		private HttpStatusCode _statusCode = HttpStatusCode.OK;

		// Token: 0x0400009F RID: 159
		private int _streamBufferSize = 1024;

		// Token: 0x040000A0 RID: 160
		private bool _useCookies;

		// Token: 0x040000A1 RID: 161
		private bool _usingCache;

		// Token: 0x040000A2 RID: 162
		private string _userAgent = "Mozilla/5.0 (Windows; U; Windows NT 5.1; en-US; rv:x.x.x) Gecko/20041107 Firefox/x.x";

		// Token: 0x040000A3 RID: 163
		public HtmlWeb.PostResponseHandler PostResponse;

		// Token: 0x040000A4 RID: 164
		public HtmlWeb.PreHandleDocumentHandler PreHandleDocument;

		// Token: 0x040000A5 RID: 165
		public HtmlWeb.PreRequestHandler PreRequest;

		// Token: 0x040000A6 RID: 166
		private static Dictionary<string, string> _mimeTypes;

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x0600018E RID: 398
		public delegate void PostResponseHandler(HttpWebRequest request, HttpWebResponse response);

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x06000192 RID: 402
		public delegate void PreHandleDocumentHandler(HtmlDocument document);

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x06000196 RID: 406
		public delegate bool PreRequestHandler(HttpWebRequest request);
	}
}
