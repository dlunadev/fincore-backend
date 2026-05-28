/** @type {import('@commitlint/types').UserConfig} */
export default {
  extends: ['@commitlint/config-conventional'],
  rules: {
    'type-enum': [
      2,
      'always',
      [
        'feat',     // nueva funcionalidad
        'fix',      // corrección de bug
        'chore',    // tareas de mantenimiento (deps, config)
        'docs',     // documentación
        'refactor', // refactoring sin cambio de comportamiento
        'test',     // tests
        'perf',     // mejoras de rendimiento
        'ci',       // cambios en CI/CD
        'build',    // cambios en build system
      ],
    ],
    'scope-enum': [
      2,
      'always',
      [
        'accounts',
        'transactions',
        'audit',
        'auth',
        'infra',
        'db',
        'docker',
        'domain',
        'application',
        'api',
      ],
    ],
    'scope-empty': [2, 'never'],
    'subject-case': [2, 'always', 'lower-case'],
    'header-max-length': [2, 'always', 100],
  },
};
