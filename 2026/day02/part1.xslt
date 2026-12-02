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
            <xsl:apply-templates select="w/p[1]">
                <xsl:with-param name="map" select="'roygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv'"/>
                <xsl:with-param name="mapindex" select="number(1)"/>
                <xsl:with-param name="travelled" select="number(0)"/>
            </xsl:apply-templates>
        </out>
    </xsl:template>


    <xsl:template match="p">
        <xsl:param name="map"/>
        <xsl:param name="mapindex"/>
        <xsl:param name="travelled"/>
        <xsl:variable name="nextmapindex">
            <xsl:choose>
                <xsl:when test="string-length($map) = $mapindex">
                    <xsl:value-of select="number(1)"/>
                </xsl:when>
                <xsl:otherwise>
                    <xsl:value-of select="$mapindex + 1"/>
                </xsl:otherwise>
            </xsl:choose>
        </xsl:variable>
        <xsl:choose>
            <xsl:when test="substring($map,$mapindex,1) = text()">
                <step><xsl:value-of select="$travelled"/></step>
                <xsl:apply-templates select="following-sibling::p[1]">
                    <xsl:with-param name="map" select="$map"/>
                    <xsl:with-param name="mapindex" select="number($nextmapindex)"/>
                    <xsl:with-param name="travelled" select="$travelled + 1"/>
                </xsl:apply-templates>
            </xsl:when>
            <xsl:otherwise>
                <xsl:apply-templates select="current()">
                    <xsl:with-param name="map" select="$map"/>
                    <xsl:with-param name="mapindex" select="number($nextmapindex)"/>
                    <xsl:with-param name="travelled" select="$travelled + 1"/>
                </xsl:apply-templates>
            </xsl:otherwise>
        </xsl:choose>
        <!--<out><xsl:copy-of select="current()"/></out>-->
    </xsl:template>

</xsl:stylesheet>