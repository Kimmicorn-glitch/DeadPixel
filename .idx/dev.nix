{ pkgs, ... }: {
  # Which nixpkgs channel to use.
  channel = "stable-24.05";

  # Packages available in the environment
  packages = [
    pkgs.dotnet-sdk_8
    pkgs.unity-editor
  ];

  # Environment variables
  env = { };

  # IDX editor configuration
  idx = {
    # VS Code extensions
    extensions = [
      "ms-dotnettools.csharp"
    ];

    # Enable previews (Unity doesn't use the web preview, but the system needs this)
    previews = {
      enable = true;
    };
  };
}
