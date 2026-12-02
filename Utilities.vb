Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.Numerics
Imports System.Runtime.CompilerServices

Public Class Utilities
    Shared Sub RenderModel(model As Wavefront, graphics As Graphics, renderMode As UShort, cameraRot As Vector3, cameraPos As Vector3, fov As Double, worldDisplacement As Vector3, worldRotation As Vector3, worldScaling As Vector3)
        Dim vertices = model.getVertices().ToArray()
        Dim projectedVertices As List(Of Vector3) = ProjectVerticesToScreenSpace(
            vertices,
            cameraRot,
            cameraPos,
            fov,
            worldDisplacement,
            worldRotation,
            worldScaling
        )

        If projectedVertices.Count = 0 Then
            Exit Sub
        End If
        Dim faces = model.getFaces()
        Dim facesSorted = faces.OrderBy(Function(f As Vector3)
                                            If IsAnyPartNaN(projectedVertices(CInt(f.X - 1))) = True Or IsAnyPartNaN(projectedVertices(CInt(f.Y - 1))) = True Or IsAnyPartNaN(projectedVertices(CInt(f.Z - 1))) = True Then
                                                Return Single.MaxValue
                                            End If
                                            Return 10000000 - Math.Min(Math.Min(projectedVertices(CInt(f.X - 1)).Z, projectedVertices(CInt(f.Y - 1)).Z), projectedVertices(CInt(f.Z - 1)).Z)
                                        End Function)

        Dim time = (DateTime.UtcNow - New DateTime(1970, 1, 1, 0, 0, 0)).TotalSeconds
        Dim pen = New Pen(Color.White)
        If (renderMode And 16) = 16 Then
            For Each face In facesSorted
                Dim px = vertices(CInt(face.X - 1))
                Dim py = vertices(CInt(face.Y - 1))
                Dim pz = vertices(CInt(face.Z - 1))

                Dim pvx = projectedVertices(CInt(face.X - 1))
                Dim pvy = projectedVertices(CInt(face.Y - 1))
                Dim pvz = projectedVertices(CInt(face.Z - 1))

                If IsAnyPartNaN(pvx) = True Or IsAnyPartNaN(pvy) = True Or IsAnyPartNaN(pvz) = True Then
                    Continue For
                End If

                Dim points As PointF() = {
                    New PointF(pvx.X, pvx.Y),
                    New PointF(pvy.X, pvy.Y),
                    New PointF(pvz.X, pvz.Y),
                    New PointF(pvx.X, pvx.Y)
                }

                Dim y1 = (py - px)
                Dim y2 = (pz - px)

                Dim h = Vector3.Cross(y1 / CSng(Vector3.Distance(y1, Vector3.Zero)), y2 / CSng(Vector3.Distance(y2, Vector3.Zero)))
                Dim n = (h / Vector3.Distance(h, Vector3.Zero))

                If Single.IsNaN(n.X) = True Or Single.IsNaN(n.Y) = True Or Single.IsNaN(n.Z) = True Then
                    Continue For
                End If

                graphics.FillPolygon(New SolidBrush(Color.FromArgb(
                                                      CInt(((1 + n.X) * 127) * Math.Abs(Math.Cos(time Mod Math.PI))),
                                                      CInt((1 + n.Y) * 127 * Math.Abs(Math.Sin(time Mod Math.PI))),
                                                      CInt((1 + n.Z) * 127 * Math.Abs(Math.Cos((time / 2) Mod Math.PI))
                                                      ))),
                points)
                Threading.Thread.Sleep(10)
                ObjectRendererForm.graphics.Render()
            Next
        End If
        If (renderMode And 8) = 8 Then
            For Each face In facesSorted
                Dim px = vertices(CInt(face.X - 1))
                Dim py = vertices(CInt(face.Y - 1))
                Dim pz = vertices(CInt(face.Z - 1))

                Dim pvx = projectedVertices(CInt(face.X - 1))
                Dim pvy = projectedVertices(CInt(face.Y - 1))
                Dim pvz = projectedVertices(CInt(face.Z - 1))

                If IsAnyPartNaN(pvx) = True Or IsAnyPartNaN(pvy) = True Or IsAnyPartNaN(pvz) = True Then
                    Continue For
                End If

                Dim points As PointF() = {
                    New PointF(pvx.X, pvx.Y),
                    New PointF(pvy.X, pvy.Y),
                    New PointF(pvz.X, pvz.Y),
                    New PointF(pvx.X, pvx.Y)
                }

                Dim y1 = (py - px)
                Dim y2 = (pz - px)

                Dim h = Vector3.Cross(y1 / CSng(Vector3.Distance(y1, Vector3.Zero)), y2 / CSng(Vector3.Distance(y2, Vector3.Zero)))
                Dim n = (h / Vector3.Distance(h, Vector3.Zero))

                If Single.IsNaN(n.X) = True Or Single.IsNaN(n.Y) = True Or Single.IsNaN(n.Z) = True Then
                    Continue For
                End If

                graphics.FillPolygon(New HatchBrush(HatchStyle.DarkHorizontal,
                                       Color.FromArgb(CInt(((1 + n.X) * 127) * Math.Abs(Math.Cos(time Mod Math.PI))),
                                                      CInt((1 + n.Y) * 127 * Math.Abs(Math.Sin(time Mod Math.PI))),
                                                      CInt((1 + n.Z) * 127 * Math.Abs(Math.Cos((time / 2) Mod Math.PI))))),
                points)
            Next
        End If
        If (renderMode And 4) = 4 Then
            For Each face In facesSorted
                Dim px = vertices(CInt(face.X - 1))
                Dim py = vertices(CInt(face.Y - 1))
                Dim pz = vertices(CInt(face.Z - 1))

                Dim pvx = projectedVertices(CInt(face.X - 1))
                Dim pvy = projectedVertices(CInt(face.Y - 1))
                Dim pvz = projectedVertices(CInt(face.Z - 1))

                If IsAnyPartNaN(pvx) = True Or IsAnyPartNaN(pvy) = True Or IsAnyPartNaN(pvz) = True Then
                    Continue For
                End If

                Dim points As PointF() = {
                    New PointF(pvx.X, pvx.Y),
                    New PointF(pvy.X, pvy.Y),
                    New PointF(pvz.X, pvz.Y),
                    New PointF(pvx.X, pvx.Y)
                }

                Dim y1 = (py - px)
                Dim y2 = (pz - px)

                Dim h = Vector3.Cross(y1 / CSng(Vector3.Distance(y1, Vector3.Zero)), y2 / CSng(Vector3.Distance(y2, Vector3.Zero)))
                Dim n = (h / Vector3.Distance(h, Vector3.Zero))

                If Single.IsNaN(n.X) = True Or Single.IsNaN(n.Y) = True Or Single.IsNaN(n.Z) = True Then
                    Continue For
                End If

                graphics.FillPolygon(New SolidBrush(Color.FromArgb(CInt((1 + n.X) * 127), CInt((1 + n.Y) * 127), CInt((1 + n.Z) * 127))), points)
            Next
        End If
        If (renderMode And 1) = 1 Then
            For Each v In projectedVertices
                If IsAnyPartNaN(v) = True Then
                    Continue For
                End If
                graphics.DrawEllipse(pen, New Rectangle(New Point(CInt(v.X), CInt(v.Y)), New Size(CInt(100 / v.Z), CInt(100 / v.Z))))
            Next
        End If
        If (renderMode And 2) = 2 Then
            For Each face In facesSorted
                If IsAnyPartNaN(projectedVertices(CInt(face.X - 1))) = True Or IsAnyPartNaN(projectedVertices(CInt(face.Y - 1))) = True Or IsAnyPartNaN(projectedVertices(CInt(face.Z - 1))) = True Then
                    Continue For
                End If

                Dim points As PointF() = {
                            New PointF(projectedVertices(CInt(face.X - 1)).X, projectedVertices(CInt(face.X - 1)).Y),
                            New PointF(projectedVertices(CInt(face.Y - 1)).X, projectedVertices(CInt(face.Y - 1)).Y),
                            New PointF(projectedVertices(CInt(face.Z - 1)).X, projectedVertices(CInt(face.Z - 1)).Y),
                            New PointF(projectedVertices(CInt(face.X - 1)).X, projectedVertices(CInt(face.X - 1)).Y)
                        }
                graphics.DrawLines(pen, points)
            Next
        End If
        If (renderMode And 2) = 2 Then
            For Each face In facesSorted
                If IsAnyPartNaN(projectedVertices(CInt(face.X - 1))) = True Or IsAnyPartNaN(projectedVertices(CInt(face.Y - 1))) = True Or IsAnyPartNaN(projectedVertices(CInt(face.Z - 1))) = True Then
                    Continue For
                End If

                Dim points As PointF() = {
                            New PointF(projectedVertices(CInt(face.X - 1)).X, projectedVertices(CInt(face.X - 1)).Y),
                            New PointF(projectedVertices(CInt(face.Y - 1)).X, projectedVertices(CInt(face.Y - 1)).Y),
                            New PointF(projectedVertices(CInt(face.Z - 1)).X, projectedVertices(CInt(face.Z - 1)).Y),
                            New PointF(projectedVertices(CInt(face.X - 1)).X, projectedVertices(CInt(face.X - 1)).Y)
                        }
                graphics.DrawLines(pen, points)
            Next
        End If
    End Sub

    Shared Function IsAnyPartNaN(ByVal v3 As Vector3) As Boolean
        If Single.IsNaN(v3.X) Or Single.IsNaN(v3.Y) Or Single.IsNaN(v3.Z) Then
            Return True
        End If
        Return False
    End Function

    Shared Sub PrintToDebugTextBox(ByVal s As String)
        ObjectRendererForm.DebugTextBox.AppendText(s + vbLf)
        ObjectRendererForm.DebugTextBox.ScrollToCaret()
    End Sub

    Shared Sub UpdateLoadedText(model As Wavefront)
        PrintToDebugTextBox($"Loaded {model.getFileName()}")
        PrintToDebugTextBox($"VertexCount: {model.getVertices().Count}")
        PrintToDebugTextBox($"FaceCount: {model.getFaces().Count}{vbLf}")
    End Sub

    Shared Function ProjectVerticesToScreenSpace(ByVal vertices() As Vector3, cameraRot As Vector3, cameraPos As Vector3, fov As Double, worldDisplacement As Vector3, worldRotation As Vector3, worldScaling As Vector3) As List(Of Vector3)
        Dim transform = Matrix4x4.Transpose(Matrix4x4.CreateTranslation(worldDisplacement))
        Dim scaling = Matrix4x4.CreateScale(worldScaling)

        Dim rotationX = Matrix4x4.CreateRotationX(worldRotation.X)
        Dim rotationY = Matrix4x4.CreateRotationY(worldRotation.Y)
        Dim rotationZ = Matrix4x4.CreateRotationZ(worldRotation.Z)
        Dim rotation = rotationZ * rotationY * rotationX

        Dim transformMat As Matrix4x4 = transform * rotation * scaling

        Dim worldVertices = New List(Of Vector3)
        For Each vertex In vertices
            worldVertices.Add(Vector3.Transform(vertex, transformMat))
        Next

        Dim viewMatrix = Matrix4x4.Transpose(
            Matrix4x4.CreateFromQuaternion(
                Quaternion.CreateFromYawPitchRoll(cameraRot.X, cameraRot.Y, cameraRot.Z)) * Matrix4x4.Transpose(Matrix4x4.CreateTranslation(cameraPos.X, cameraPos.Y, cameraPos.Z)))
        Dim cameraVertices = New List(Of Vector3)

        For Each vertex In worldVertices
            cameraVertices.Add(Vector3.Transform(vertex, viewMatrix))
        Next

        Dim screenPos = New List(Of Vector3)
        Dim projMat = Matrix4x4.CreatePerspectiveFieldOfView(CSng(fov), CSng(ObjectRendererForm.rendererWindowSize.Width / ObjectRendererForm.rendererWindowSize.Height), 0.001, 1000)

        For Each vertex In cameraVertices
            Dim clip = Vector4.Transform(
                New Vector4(vertex, 1.0F), projMat
            )
            If clip.W > 0.0F Then
                Dim ndcX = clip.X / clip.W
                Dim ndcY = clip.Y / clip.W
                Dim ndcZ = clip.Z / clip.W

                screenPos.Add(New Vector3(ndcX, ndcY, ndcZ))
                Continue For
            End If
            screenPos.Add(Vector3.NaN)
        Next

        Dim x = 0
        Dim pixelBuffer = New List(Of Vector3)
        For Each pos In screenPos
            Dim pixel = New Vector3 With
            {
                .X = ((pos.X + 1) / 2) * ObjectRendererForm.rendererWindowSize.Width,
                .Y = ((1 - pos.Y) / 2) * ObjectRendererForm.rendererWindowSize.Height,
                .Z = Vector3.Distance(cameraVertices(x), Vector3.Zero)
            }
            If IsAnyPartNaN(pixel) = True Or Math.Abs(pixel.X) > Short.MaxValue Or Math.Abs(pixel.Y) > Short.MaxValue Or Math.Abs(pixel.Z) > Short.MaxValue Then
                pixelBuffer.Add(Vector3.NaN)
                x += 1
                Continue For
            End If
            pixelBuffer.Add(pixel)
            x += 1
        Next
        Return pixelBuffer
    End Function
    Shared Function MoveRelativeToCamera(ByVal v As Vector3, ByVal cameraRot As Vector3) As Vector3
        Dim q = Quaternion.CreateFromYawPitchRoll(cameraRot.X, cameraRot.Y, cameraRot.Z)
        Return Vector3.Transform(v, q)
    End Function
End Class
