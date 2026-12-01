using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CSharpScript.Rewriting;

public sealed class PublicSyntaxRewriter : CSharpSyntaxRewriter
{
    public override SyntaxNode? Visit(SyntaxNode? node)
    {
        var visited = base.Visit(node);
        return visited is MemberDeclarationSyntax member ? MakePublic(member) : visited;
    }

    private static MemberDeclarationSyntax MakePublic(MemberDeclarationSyntax node)
    {
        if (node is GlobalStatementSyntax or IncompleteMemberSyntax or NamespaceDeclarationSyntax
            or FileScopedNamespaceDeclarationSyntax or EnumMemberDeclarationSyntax or DestructorDeclarationSyntax)
        {
            return node;
        }

        if (node is ConstructorDeclarationSyntax { Modifiers: var modifiers } &&
            modifiers.Any(SyntaxKind.StaticKeyword))
        {
            return node;
        }

        if (node is MethodDeclarationSyntax { ExplicitInterfaceSpecifier: not null } or
            PropertyDeclarationSyntax { ExplicitInterfaceSpecifier: not null } or
            EventDeclarationSyntax { ExplicitInterfaceSpecifier: not null })
        {
            return node;
        }

        var original = node.Modifiers;
        var hasPublic = original.Any(SyntaxKind.PublicKeyword);
        var kept = original
            .Where(token => token.IsKind(SyntaxKind.PublicKeyword) || !IsAccessModifier(token.Kind()))
            .ToList();

        if (hasPublic && kept.Count == original.Count)
        {
            return node;
        }

        if (hasPublic)
        {
            return node.WithModifiers(SyntaxFactory.TokenList(kept));
        }

        var leading = original.Count > 0
            ? original[0].LeadingTrivia
            : node.GetFirstToken().LeadingTrivia;

        if (kept.Count > 0 && original.Count > 0 && kept[0] == original[0])
        {
            kept[0] = kept[0].WithLeadingTrivia(default(SyntaxTriviaList));
        }

        if (original.Count == 0)
        {
            var firstToken = node.GetFirstToken();
            node = node.ReplaceToken(firstToken, firstToken.WithLeadingTrivia(default(SyntaxTriviaList)));
        }

        var publicToken = SyntaxFactory.Token(SyntaxKind.PublicKeyword)
            .WithLeadingTrivia(leading)
            .WithTrailingTrivia(SyntaxFactory.Space);

        return node.WithModifiers(SyntaxFactory.TokenList([publicToken, .. kept]));
    }

    private static bool IsAccessModifier(SyntaxKind kind) => kind is
        SyntaxKind.PublicKeyword or
        SyntaxKind.PrivateKeyword or
        SyntaxKind.ProtectedKeyword or
        SyntaxKind.InternalKeyword or
        SyntaxKind.FileKeyword;
}
