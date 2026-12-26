# Quadro visual do projeto

`build_board.py` lê stories, status de sprint, marco, aprovações de QA e commits (`Story: <id>`) e gera
`production/board/index.html` a partir de `template.html`. Só observa os arquivos.

Artifact no claude.ai (privado do Victor): slug `fae48264-d899-4111-a765-b6173226d0b5`.

Atualizar a cada story ou sprint fechado:

1. `python tools/board/build_board.py`
2. Republicar `production/board/index.html` como `index.html` no artifact acima (publish_files com o slug e a
   versão atual dada por get_artifact).
