Imports System.Numerics

Public Class Wavefront
    ' Waveform file loader
    Private vertices As List(Of Vector3) = New List(Of Vector3)
    Private textureCoordinates As List(Of Vector3) = New List(Of Vector3)
    Private vertexNormals As List(Of Vector3) = New List(Of Vector3)
    Private faceElement As List(Of Vector3) = New List(Of Vector3)
    Private lineElement As List(Of List(Of Integer)) = New List(Of List(Of Integer))
    Private textureIndexes As List(Of Vector3) = New List(Of Vector3)
    Private normalIndexes As List(Of Vector3) = New List(Of Vector3)
    Private fileName As String

    ' Face elements cant reference texture coordinates
    ' Parameter space vertices are ignored
    ' # are comments

    Function loadWaveFrontObj(ByVal fileLocation As String) As Integer
        fileName = fileLocation
        Dim fileText As String
        Try
            fileText = My.Computer.FileSystem.ReadAllText(fileLocation)
        Catch ex As Exception
            Return 1
        End Try

        For Each fileLine As String In fileText.Split(vbLf)
            Dim fileSplit = fileLine.Split(" ")
            Dim command As String = fileSplit(0)
            Select Case command
                Case "v"
                    Dim i = 0
                    Dim vec As Single() = {0F, 0F, 0F}
                    For Each part In fileSplit
                        If part.Contains(" ") Or part = command Or part = "" Then
                            Continue For
                        End If
                        vec(i) = CSng(part)
                        i += 1
                        If i >= 3 Then
                            Exit For
                        End If
                    Next
                    vertices.Add(New Vector3(vec(0), vec(1), vec(2)))
                Case "vt"
                    Dim vec As Single() = {0F, 0F, 0F}
                    Dim i = 0

                    For Each part In fileSplit
                        If part.Contains(" ") Or part = command Or part = "" Then
                            Continue For
                        End If
                        vec(i) = CSng(part)
                        i += 1
                        If i >= 3 Then
                            Exit For
                        End If
                    Next
                    textureCoordinates.Add(New Vector3(vec(0), vec(1), vec(2)))
                Case "vn"
                    Dim i = 0
                    Dim vec As Single() = {0F, 0F, 0F}
                    For Each part In fileSplit
                        If part.Contains(" ") Or part = command Or part = "" Then
                            Continue For
                        End If
                        vec(i) = CSng(part)
                        i += 1
                        If i >= 3 Then
                            Exit For
                        End If
                    Next
                    vertexNormals.Add(New Vector3(vec(0), vec(1), vec(2)))
                Case "f"
                    Dim vec As Single(,) = {{0F, 0F, 0F}, {0F, 0F, 0F}, {0F, 0F, 0F}}
                    Dim element = 0
                    For Each part In fileSplit
                        If part = command Or part.Contains(" ") Or part = "" Then
                            Continue For
                        End If
                        Dim elements = part.Split("/")
                        Dim i = 0
                        For Each e In elements
                            Dim value = -1.0F
                            If e <> "" Then
                                value = Convert.ToSingle(e)
                            End If
                            vec(element, i) = value
                            i += 1

                        Next
                        element += 1
                        If element = 3 Then
                            Exit For
                        End If
                    Next
                    faceElement.Add(New Vector3(vec(0, 0), vec(1, 0), vec(2, 0)))
                    textureIndexes.Add(New Vector3(vec(0, 1), vec(1, 1), vec(2, 1)))
                    normalIndexes.Add(New Vector3(vec(0, 2) - 1, vec(1, 2) - 1, vec(2, 2) - 1))
                Case "l"
                    Dim connections As List(Of Integer) = New List(Of Integer)
                    For Each part In fileSplit
                        If part = command Or part.Contains(" ") Or part = "" Then
                            Continue For
                        End If
                        connections.Add(CInt(part))
                    Next
                    lineElement.Add(connections)
                Case Else
                    ' Comment or invalid
                    Continue For
            End Select
        Next

        Return 0
    End Function
    Function getFileName() As String
        Return Me.fileName
    End Function
    Function unloadWaveFront() As Integer
        vertices = New List(Of Vector3)
        textureCoordinates = New List(Of Vector3)
        vertexNormals = New List(Of Vector3)
        faceElement = New List(Of Vector3)
        lineElement = New List(Of List(Of Integer))
        textureIndexes = New List(Of Vector3)
        normalIndexes = New List(Of Vector3)
        fileName = ""
        Return 0
    End Function

    Function getVertexNormalIndices() As List(Of Vector3)
        Return Me.normalIndexes
    End Function
    Function getVertices() As List(Of Vector3)
        Return Me.vertices
    End Function
    Function getTextureCoordinates() As List(Of Vector3)
        Return Me.textureCoordinates
    End Function
    Function getVertexNormals() As List(Of Vector3)
        Return Me.vertexNormals
    End Function
    Function getFaces() As List(Of Vector3)
        Return Me.faceElement
    End Function
    Function getLines() As List(Of List(Of Integer))
        Return Me.lineElement
    End Function

End Class
