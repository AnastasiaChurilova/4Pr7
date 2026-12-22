#!/usr/bin/env python3
"""
Генератор параметризованных NUnit-тестов на основе YAML-спецификации.
Зависимости: pyyaml (pip install pyyaml)
"""
import yaml
import argparse
from pathlib import Path
from typing import Dict, List, Any

TEST_FILE_TEMPLATE = """// AUTO-GENERATED TESTS. DO NOT EDIT MANUALLY.
// Source: {spec_source}
// Generator: gen_tests.py v1.0
using System;
using NUnit.Framework;
using Module.Core;

namespace Module.Tests
{{
    [TestFixture]
    [Description("Автоматически сгенерированные тесты для {module_name}")]
    public class {module_name}GeneratedTests
    {{
        private I{module_name} _sut;

        [SetUp]
        public void SetUp()
        {{
            _sut = new {module_name}();
        }}

{test_methods}
    }}
}}
"""

TEST_METHOD_TEMPLATE = """        [Test]
        [Description("Класс эквивалентности: {case_desc}")]
        public void Test_{method_name}_{case_name}()
        {{
            // Arrange
            // Pre: {pre}
            // Expected: {expected}

            // Act
            {act_code}

            // Assert
            // Post: {post}
            {assert_code}
        }}
"""

def load_spec(path: str) -> Dict[str, Any]:
    with open(path, "r", encoding="utf-8") as f:
        return yaml.safe_load(f)

def format_cs(value: Any) -> str:
    if value is None:
        return "null"
    if isinstance(value, bool):
        return "true" if value else "false"
    if isinstance(value, str):
        return f'"{value}"'
    return str(value)

def sanitize(name: str) -> str:
    for ch in " ()[]{}.,-":
        name = name.replace(ch, "_")
    return name

def generate_method_tests(method: Dict[str, Any]) -> List[str]:
    blocks = []
    mname = method["name"]
    sig = method["signature"]
    for eq in method.get("equivalence_classes", []):
        inputs_str = ", ".join(format_cs(i) for i in eq["inputs"])
        exc = eq.get("expects_exception")
        if sig.startswith("void"):
            act = f"_sut.{mname}({inputs_str});"
        else:
            act = f"var result = _sut.{mname}({inputs_str});"

        if exc:
            assert_code = f'Assert.Throws<{exc}>(() => _sut.{mname}({inputs_str}));'
            act = "// act внутри Assert.Throws"
        elif sig.startswith("double"):
            assert_code = f'Assert.AreEqual({eq["expected"]}, result, 0.0001);'
        elif sig.startswith("void"):
            assert_code = 'Assert.Pass("void method executed without exception");'
        else:
            assert_code = f'Assert.AreEqual({eq["expected"]}, result);'

        blocks.append(TEST_METHOD_TEMPLATE.format(
            case_desc=eq["case"],
            method_name=mname,
            case_name=sanitize(eq["case"]),
            pre=method["pre"],
            expected=eq["expected"],
            act_code=act,
            post=method["post"],
            assert_code=assert_code
        ))
    return blocks

def render_and_save(spec: Dict[str, Any], config: Dict[str, Any]) -> None:
    module = spec["module"]
    methods = []
    for m in spec["methods"]:
        methods.extend(generate_method_tests(m))
    content = TEST_FILE_TEMPLATE.format(
        spec_source=config.get("spec_path", "N/A"),
        module_name=module,
        test_methods="\n".join(methods)
    )
    out_dir = Path(config.get("output_dir", "tests/Module.Tests"))
    out_dir.mkdir(parents=True, exist_ok=True)
    out_file = out_dir / f"{module}GeneratedTests.cs"
    out_file.write_text(content, encoding="utf-8")
    print(f"[OK] Сгенерирован файл: {out_file}")
    print(f"     Методов покрыто: {len(spec['methods'])}")
    print(f"     Тестов сгенерировано: {sum(len(m.get('equivalence_classes', [])) for m in spec['methods'])}")

if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--config", default="config.yaml")
    args = parser.parse_args()
    with open(args.config, "r", encoding="utf-8") as f:
        config = yaml.safe_load(f)
    spec = load_spec(config["spec_path"])
    render_and_save(spec, config)
