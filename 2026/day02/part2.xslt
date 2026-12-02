<?xml version="1.0"?>
<xsl:stylesheet version="1.0"
xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
<!-- Use https://xsltplayground.com/ 
Create-InputFile.ps1
param(
    [string] $Map
)
"<w>"
for ($i = 0; $i -lt $map.length; $i = $i + 1)
{
    "<p>$($Map[$i])</p>"
}
"</w>"


Transform-Xml.ps1

param(
    [string]$XmlText,
    [string]$XslFullPath
)
$inputstream = new-object System.IO.MemoryStream
$xmlvar = new-object System.IO.StreamWriter($inputstream)
$xmlvar.Write("$XmlText")
$xmlvar.Flush()
$inputstream.position = 0
$xml = new-object System.Xml.XmlTextReader($inputstream)

$output = New-Object System.IO.MemoryStream
$xslt = New-Object System.Xml.Xsl.XslCompiledTransform
$arglist = new-object System.Xml.Xsl.XsltArgumentList
$reader = new-object System.IO.StreamReader($output)
$xslt.Load($XslFullPath)
$xslt.Transform($xml, $arglist, $output)
$output.position = 0

$transformed = [string]$reader.ReadToEnd()
$reader.Close()
return $transformed

-->
    <xsl:template match="/">
        <out>
            <xsl:apply-templates select="w">
                <xsl:with-param name="letters" select="'oygbvr'"/>
                <xsl:with-param name="lettersindex" select="number(6)"/>
                <xsl:with-param name="travelled" select="number(1)"/>
                <xsl:with-param name="lastmatchedlettersindex" select="number(7)"/>
            </xsl:apply-templates>
        </out>
    </xsl:template>


    <xsl:template match="w">
        <xsl:param name="letters"/>
        <xsl:param name="lettersindex"/>
        <xsl:param name="travelled"/>
        <xsl:param name="lastmatchedlettersindex"/>
        <xsl:variable name="matched" select="p[text() = substring($letters,$lettersindex,1)]" />
        <xsl:variable name="travelleddelta">
            <xsl:choose>
                <xsl:when test="count($matched) &gt; 0">
                    <xsl:value-of select="(6 + $lettersindex - $lastmatchedlettersindex) +  ((count($matched) -1) * 6)"/>
                </xsl:when>
                <xsl:otherwise>
                    <xsl:value-of select="number(0)"/>
                </xsl:otherwise>
            </xsl:choose>
        </xsl:variable>
        <xsl:variable name="nextmatchedlettersindex">
            <xsl:choose>
                <xsl:when test="count($matched) &gt; 0">
                    <xsl:value-of select="$lettersindex"/>
                </xsl:when>
                <xsl:otherwise>
                    <xsl:value-of select="$lastmatchedlettersindex"/>
                </xsl:otherwise>
            </xsl:choose>
        </xsl:variable>
        <xsl:choose>
            <xsl:when test="$lettersindex &gt; 1">
                <xsl:apply-templates select="current()">
                    <xsl:with-param name="letters" select="$letters"/>
                    <xsl:with-param name="lettersindex" select="$lettersindex - 1"/>
                    <xsl:with-param name="lastmatchedlettersindex" select="$nextmatchedlettersindex"/>
                    <xsl:with-param name="travelled" select="$travelled + $travelleddelta"/>
                </xsl:apply-templates>
            </xsl:when>
            <xsl:otherwise>
                <end><xsl:value-of select="$travelled + $travelleddelta"/></end>
            </xsl:otherwise>
        </xsl:choose>
    </xsl:template>

</xsl:stylesheet>