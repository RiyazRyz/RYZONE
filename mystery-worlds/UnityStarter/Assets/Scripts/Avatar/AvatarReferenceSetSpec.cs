using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// MYSTERY WORLDS avatar reference-set specification.
/// Tracks the views and expressions an external AI service should return.
/// This does NOT generate images or a 3D model by itself.
/// </summary>
public class AvatarReferenceSetSpec : MonoBehaviour
{
    public enum ViewAngle
    {
        Front,
        Back,
        Left,
        Right,
        Top,
        Bottom
    }

    public enum Expression
    {
        Neutral,
        Happy,
        Surprised,
        Focused,
        Sad
    }

    [Serializable]
    public class ReferenceAsset
    {
        public ViewAngle angle;
        [Tooltip("Opaque asset ID from the approved generation/storage service.")]
        public string assetId;
    }

    [Serializable]
    public class ExpressionAsset
    {
        public Expression expression;
        [Tooltip("Opaque asset ID from the approved generation/storage service.")]
        public string assetId;
    }

    [Header("Required reference views")]
    [SerializeField] private List<ReferenceAsset> views = new List<ReferenceAsset>();

    [Header("Facial expression references")]
    [SerializeField] private List<ExpressionAsset> expressions = new List<ExpressionAsset>();

    public IReadOnlyList<ReferenceAsset> Views => views;
    public IReadOnlyList<ExpressionAsset> Expressions => expressions;

    public event Action ReferenceSetCompleted;

    public bool SetView(ViewAngle angle, string assetId)
    {
        if (string.IsNullOrWhiteSpace(assetId)) return false;

        ReferenceAsset existing = views.Find(item => item != null && item.angle == angle);
        if (existing == null)
        {
            existing = new ReferenceAsset { angle = angle };
            views.Add(existing);
        }

        existing.assetId = assetId;
        TryComplete();
        return true;
    }

    public bool SetExpression(Expression expression, string assetId)
    {
        if (string.IsNullOrWhiteSpace(assetId)) return false;

        ExpressionAsset existing = expressions.Find(item =>
            item != null && item.expression == expression);

        if (existing == null)
        {
            existing = new ExpressionAsset { expression = expression };
            expressions.Add(existing);
        }

        existing.assetId = assetId;
        TryComplete();
        return true;
    }

    public bool HasRequiredViews()
    {
        return HasView(ViewAngle.Front) &&
               HasView(ViewAngle.Back) &&
               HasView(ViewAngle.Left) &&
               HasView(ViewAngle.Right);
    }

    public bool HasCoreExpressions()
    {
        return HasExpression(Expression.Neutral) &&
               HasExpression(Expression.Happy) &&
               HasExpression(Expression.Surprised) &&
               HasExpression(Expression.Focused);
    }

    public bool IsReadyFor3DModeling()
    {
        return HasRequiredViews() && HasCoreExpressions();
    }

    private bool HasView(ViewAngle angle)
    {
        ReferenceAsset item = views.Find(entry =>
            entry != null && entry.angle == angle);
        return item != null && !string.IsNullOrWhiteSpace(item.assetId);
    }

    private bool HasExpression(Expression expression)
    {
        ExpressionAsset item = expressions.Find(entry =>
            entry != null && entry.expression == expression);
        return item != null && !string.IsNullOrWhiteSpace(item.assetId);
    }

    private void TryComplete()
    {
        if (IsReadyFor3DModeling())
            ReferenceSetCompleted?.Invoke();
    }
}
